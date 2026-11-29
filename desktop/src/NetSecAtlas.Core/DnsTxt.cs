using System.Buffers.Binary;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace NetSecAtlas.Core;

public sealed record DnsTxtResult(bool Ok, string? Error, IReadOnlyList<string> Records, string Server);

/// <summary>DNS TXT lookup (type 16) over UDP, with TCP if the answer is truncated. No API key.</summary>
public static class DnsTxt
{
    const ushort TypeTxt = 16;

    public static async Task<DnsTxtResult> LookupAsync(string name, CancellationToken ct = default)
    {
        name = NormalizeName(name);
        if (string.IsNullOrEmpty(name)) return new(false, Tr.T("Enter a domain name.", "أدخل اسم نطاق."), Array.Empty<string>(), "");

        var servers = SystemResolvers().ToList();
        if (servers.Count == 0) servers.Add(IPAddress.Parse("1.1.1.1"));

        Exception? last = null;
        foreach (var server in servers)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var records = await QueryAsync(server, name, ct).ConfigureAwait(false);
                if (records != null) return new(true, null, records, server.ToString());
            }
            catch (Exception ex) when (ex is not OperationCanceledException || ct.IsCancellationRequested is false)
            {
                last = ex;
            }
        }
        return new(false, last?.GetBaseException().Message ?? Tr.T("No DNS response.", "لا رد من DNS."), Array.Empty<string>(), servers[0].ToString());
    }

    public static string NormalizeName(string raw)
    {
        var s = (raw ?? "").Trim();
        if (s.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || s.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            if (Uri.TryCreate(s, UriKind.Absolute, out var u)) s = u.Host;
        }
        var slash = s.IndexOf('/');
        if (slash >= 0) s = s[..slash];
        return s.Trim().Trim('.').ToLowerInvariant();
    }

    static IEnumerable<IPAddress> SystemResolvers() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .SelectMany(n => n.GetIPProperties().DnsAddresses)
            .Where(a => a.AddressFamily is AddressFamily.InterNetwork or AddressFamily.InterNetworkV6)
            .Distinct();

    static async Task<IReadOnlyList<string>?> QueryAsync(IPAddress server, string name, CancellationToken ct)
    {
        var id = (ushort)Random.Shared.Next(1, 65535);
        var query = DnsWire.BuildQuery(id, name, TypeTxt);
        var endpoint = new IPEndPoint(server, 53);

        using var udp = new UdpClient(server.AddressFamily);
        udp.Client.ReceiveTimeout = 4000;
        await udp.SendAsync(query, endpoint, ct).ConfigureAwait(false);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(4000);
        var response = await udp.ReceiveAsync(cts.Token).ConfigureAwait(false);
        var msg = response.Buffer;
        var header = DnsWire.ParseHeader(msg);
        if (header is null || header.Id != id) return null;
        if (header.Rcode == 3) return Array.Empty<string>(); // NXDOMAIN: no records
        if (header.Rcode != 0) throw new InvalidOperationException($"DNS rcode {header.Rcode}");
        if (header.Truncated)
        {
            msg = await QueryTcpAsync(endpoint, query, ct).ConfigureAwait(false);
            header = DnsWire.ParseHeader(msg);
            if (header is null || header.Id != id) return null;
            if (header.Rcode == 3) return Array.Empty<string>();
            if (header.Rcode != 0) throw new InvalidOperationException($"DNS rcode {header.Rcode}");
        }
        return ParseTxtAnswers(msg);
    }

    static async Task<byte[]> QueryTcpAsync(IPEndPoint endpoint, byte[] query, CancellationToken ct)
    {
        using var tcp = new TcpClient(endpoint.AddressFamily);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(5000);
        await tcp.ConnectAsync(endpoint.Address, 53, cts.Token).ConfigureAwait(false);
        var stream = tcp.GetStream();
        var len = new byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(len, (ushort)query.Length);
        await stream.WriteAsync(len, cts.Token).ConfigureAwait(false);
        await stream.WriteAsync(query, cts.Token).ConfigureAwait(false);
        if (await stream.ReadAsync(len, cts.Token).ConfigureAwait(false) < 2) throw new InvalidOperationException("short TCP DNS length");
        var n = BinaryPrimitives.ReadUInt16BigEndian(len);
        var buf = new byte[n];
        var off = 0;
        while (off < n)
        {
            var read = await stream.ReadAsync(buf.AsMemory(off, n - off), cts.Token).ConfigureAwait(false);
            if (read == 0) throw new InvalidOperationException("short TCP DNS body");
            off += read;
        }
        return buf;
    }

    /// <summary>Extract TXT strings from a DNS response. Public so unit tests can feed a captured packet.</summary>
    public static IReadOnlyList<string> ParseTxtAnswers(ReadOnlySpan<byte> msg)
    {
        if (msg.Length < 12) return Array.Empty<string>();
        int qd = BinaryPrimitives.ReadUInt16BigEndian(msg[4..]);
        int an = BinaryPrimitives.ReadUInt16BigEndian(msg[6..]);
        int offset = 12;
        for (int i = 0; i < qd; i++)
        {
            if (!SkipName(msg, ref offset)) return Array.Empty<string>();
            offset += 4; // qtype + qclass
            if (offset > msg.Length) return Array.Empty<string>();
        }
        var list = new List<string>();
        for (int i = 0; i < an; i++)
        {
            if (!SkipName(msg, ref offset)) break;
            if (offset + 10 > msg.Length) break;
            ushort type = BinaryPrimitives.ReadUInt16BigEndian(msg[offset..]);
            offset += 8; // type, class, ttl
            ushort rdlen = BinaryPrimitives.ReadUInt16BigEndian(msg[offset..]);
            offset += 2;
            if (offset + rdlen > msg.Length) break;
            if (type == TypeTxt)
            {
                var text = ReadTxtRdata(msg.Slice(offset, rdlen));
                if (text.Length > 0) list.Add(text);
            }
            offset += rdlen;
        }
        return list;
    }

    static string ReadTxtRdata(ReadOnlySpan<byte> rdata)
    {
        var sb = new StringBuilder();
        int i = 0;
        while (i < rdata.Length)
        {
            int n = rdata[i++];
            if (i + n > rdata.Length) break;
            sb.Append(Encoding.ASCII.GetString(rdata.Slice(i, n)));
            i += n;
        }
        return sb.ToString();
    }

    static bool SkipName(ReadOnlySpan<byte> msg, ref int offset)
    {
        int hops = 0;
        bool jumped = false;
        int end = offset;
        while (offset < msg.Length && hops++ < 32)
        {
            byte len = msg[offset];
            if (len == 0) { if (!jumped) end = offset + 1; offset = jumped ? end : offset + 1; return true; }
            if ((len & 0xC0) == 0xC0)
            {
                if (offset + 1 >= msg.Length) return false;
                if (!jumped) end = offset + 2;
                offset = ((len & 0x3F) << 8) | msg[offset + 1];
                jumped = true;
                continue;
            }
            offset += 1 + len;
        }
        return false;
    }
}
