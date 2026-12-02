using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace NetSecAtlas.Core;

public sealed record DnsRecord(string Name, string Type, uint Ttl, string Value, string Section);

public sealed record DnsLookupResult(
    string Query, string Type, string Server, int Rcode, bool Authoritative, bool Truncated, bool ViaTcp,
    double Milliseconds, IReadOnlyList<DnsRecord> Records, string? Error)
{
    public bool Ok => Error is null && Rcode == 0;
    public string RcodeName => DnsLookup.RcodeName(Rcode);
}

/// <summary>
/// DNS record lookup (A, AAAA, CNAME, MX, NS, TXT, SOA, CAA, SRV, PTR) straight over UDP/TCP port 53 to the resolver you pick,
/// like nslookup or dig. No API key and no third-party web service.
/// </summary>
public static class DnsLookup
{
    public static readonly string[] Types = { "A", "AAAA", "CNAME", "MX", "NS", "TXT", "SOA", "CAA", "SRV", "PTR" };
    /// <summary>Record types queried by "All common types" (ANY is deprecated by RFC 8482, so each type is asked separately).</summary>
    public static readonly string[] CommonTypes = { "A", "AAAA", "CNAME", "MX", "NS", "TXT", "SOA", "CAA" };

    public static readonly (string Name, string Address)[] PublicResolvers =
    {
        ("Cloudflare", "1.1.1.1"), ("Google Public DNS", "8.8.8.8"), ("Quad9", "9.9.9.9"), ("OpenDNS", "208.67.222.222"),
    };

    public static ushort TypeCode(string type) => type.ToUpperInvariant() switch
    {
        "A" => 1, "NS" => 2, "CNAME" => 5, "SOA" => 6, "PTR" => 12, "MX" => 15, "TXT" => 16, "AAAA" => 28, "SRV" => 33, "CAA" => 257,
        _ => throw new ArgumentException($"Unsupported record type: {type}"),
    };

    public static string TypeName(ushort code) => code switch
    {
        1 => "A", 2 => "NS", 5 => "CNAME", 6 => "SOA", 12 => "PTR", 15 => "MX", 16 => "TXT", 28 => "AAAA", 33 => "SRV", 257 => "CAA",
        46 => "RRSIG", 47 => "NSEC", 48 => "DNSKEY", 43 => "DS", 65 => "HTTPS", 64 => "SVCB",
        _ => "TYPE" + code,
    };

    public static string RcodeName(int rcode) => rcode switch
    {
        0 => "NOERROR", 1 => "FORMERR", 2 => "SERVFAIL", 3 => "NXDOMAIN", 4 => "NOTIMP", 5 => "REFUSED", _ => "RCODE " + rcode,
    };

    public static string RcodeExplain(int rcode) => rcode switch
    {
        0 => Tr.T("The server answered normally.", "الخادم أجاب بشكل طبيعي."),
        1 => Tr.T("The server could not read the query (format error).", "الخادم لم يفهم الاستعلام (خطأ في الصيغة)."),
        2 => Tr.T("The resolver failed to get an answer. Common causes: broken DNSSEC, or the domain's name servers are down or unreachable.",
                  "المحلّل فشل في الحصول على إجابة. أسباب شائعة: خلل في DNSSEC، أو خوادم أسماء النطاق متوقفة أو لا يمكن الوصول إليها."),
        3 => Tr.T("The name does not exist (NXDOMAIN). Check the spelling, or the record has not been created yet.",
                  "الاسم غير موجود (NXDOMAIN). راجع الكتابة، أو أن السجل لم يُنشأ بعد."),
        4 => Tr.T("The server does not support this kind of query.", "الخادم لا يدعم هذا النوع من الاستعلام."),
        5 => Tr.T("The server refused the query (REFUSED). It may only answer its own network, or only for zones it hosts. Try a public resolver.",
                  "الخادم رفض الاستعلام (REFUSED). قد لا يجيب إلا لشبكته أو للنطاقات التي يستضيفها. جرّب محلّلًا عامًا."),
        _ => "",
    };

    /// <summary>Turns an IPv4/IPv6 address into its reverse-lookup name (in-addr.arpa / ip6.arpa). Null if not an IP.</summary>
    public static string? ReverseName(string input)
    {
        if (!IPAddress.TryParse((input ?? "").Trim(), out var ip)) return null;
        var b = ip.GetAddressBytes();
        if (ip.AddressFamily == AddressFamily.InterNetwork)
            return $"{b[3]}.{b[2]}.{b[1]}.{b[0]}.in-addr.arpa";
        var sb = new StringBuilder();
        for (int i = b.Length - 1; i >= 0; i--)
            sb.Append((b[i] & 0xF).ToString("x")).Append('.').Append((b[i] >> 4).ToString("x")).Append('.');
        return sb.Append("ip6.arpa").ToString();
    }

    /// <summary>Normalizes what the user typed into a query name. An IP with type PTR becomes its reverse name.</summary>
    public static string QueryName(string input, string type)
    {
        var raw = (input ?? "").Trim();
        if (type.Equals("PTR", StringComparison.OrdinalIgnoreCase) && ReverseName(raw) is { } rev) return rev;
        var name = DnsTxt.NormalizeName(raw);
        try { name = new IdnMapping().GetAscii(name); } catch (ArgumentException) { }
        return name;
    }

    public static IEnumerable<IPAddress> SystemResolvers() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up)
            .SelectMany(n => n.GetIPProperties().DnsAddresses)
            .Where(a => a.AddressFamily == AddressFamily.InterNetwork || (a.AddressFamily == AddressFamily.InterNetworkV6 && !a.IsIPv6SiteLocal))
            .Distinct();

    public static async Task<DnsLookupResult> QueryAsync(string input, string type, IPAddress server, int timeoutMs = 4000, CancellationToken ct = default)
    {
        type = type.ToUpperInvariant();
        var name = QueryName(input, type);
        if (string.IsNullOrEmpty(name))
            return new(input, type, server.ToString(), -1, false, false, false, 0, Array.Empty<DnsRecord>(), Tr.T("Enter a domain name or an IP address.", "أدخل اسم نطاق أو عنوان IP."));
        byte[] query;
        var id = (ushort)Random.Shared.Next(1, 65535);
        try { query = DnsWire.BuildQuery(id, name, TypeCode(type)); }
        catch (ArgumentException) { return new(name, type, server.ToString(), -1, false, false, false, 0, Array.Empty<DnsRecord>(), Tr.T("That is not a valid DNS name.", "هذا ليس اسم DNS صالحًا.")); }

        var endpoint = new IPEndPoint(server, 53);
        var sw = Stopwatch.StartNew();
        try
        {
            byte[] msg;
            bool viaTcp = false;
            using (var udp = new UdpClient(server.AddressFamily))
            {
                await udp.SendAsync(query, endpoint, ct).ConfigureAwait(false);
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(timeoutMs);
                while (true)
                {
                    var r = await udp.ReceiveAsync(cts.Token).ConfigureAwait(false);
                    if (r.Buffer.Length >= 2 && BinaryPrimitives.ReadUInt16BigEndian(r.Buffer) == id) { msg = r.Buffer; break; }
                }
            }
            var h = DnsWire.ParseHeader(msg);
            if (h is { Truncated: true })
            {
                msg = await QueryTcpAsync(endpoint, query, timeoutMs, ct).ConfigureAwait(false);
                viaTcp = true;
            }
            sw.Stop();
            var parsed = Parse(msg);
            if (parsed is null) return new(name, type, server.ToString(), -1, false, false, viaTcp, sw.Elapsed.TotalMilliseconds, Array.Empty<DnsRecord>(), Tr.T("The DNS answer could not be read.", "تعذّرت قراءة رد DNS."));
            return new(name, type, server.ToString(), parsed.Value.Rcode, parsed.Value.Aa, parsed.Value.Tc, viaTcp, Math.Round(sw.Elapsed.TotalMilliseconds, 1), parsed.Value.Records, null);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return new(name, type, server.ToString(), -1, false, false, false, timeoutMs, Array.Empty<DnsRecord>(),
                Tr.T($"No answer from {server} within {timeoutMs / 1000} s. The server may be unreachable, or port 53 is blocked on this network.",
                     $"لا رد من {server} خلال {timeoutMs / 1000} ثانية. قد يكون الخادم غير متاح، أو المنفذ 53 محجوب على هذه الشبكة."));
        }
        catch (SocketException ex)
        {
            return new(name, type, server.ToString(), -1, false, false, false, 0, Array.Empty<DnsRecord>(), ex.Message);
        }
    }

    static async Task<byte[]> QueryTcpAsync(IPEndPoint endpoint, byte[] query, int timeoutMs, CancellationToken ct)
    {
        using var tcp = new TcpClient(endpoint.AddressFamily);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeoutMs + 1000);
        await tcp.ConnectAsync(endpoint.Address, 53, cts.Token).ConfigureAwait(false);
        var stream = tcp.GetStream();
        var len = new byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(len, (ushort)query.Length);
        await stream.WriteAsync(len, cts.Token).ConfigureAwait(false);
        await stream.WriteAsync(query, cts.Token).ConfigureAwait(false);
        await stream.ReadExactlyAsync(len, cts.Token).ConfigureAwait(false);
        var buf = new byte[BinaryPrimitives.ReadUInt16BigEndian(len)];
        await stream.ReadExactlyAsync(buf, cts.Token).ConfigureAwait(false);
        return buf;
    }

    /// <summary>Parses a full DNS response (answer, authority and additional sections). Public for unit tests.</summary>
    public static (int Rcode, bool Aa, bool Tc, List<DnsRecord> Records)? Parse(ReadOnlySpan<byte> msg)
    {
        if (msg.Length < 12) return null;
        ushort flags = BinaryPrimitives.ReadUInt16BigEndian(msg[2..]);
        if ((flags & 0x8000) == 0) return null;
        int qd = BinaryPrimitives.ReadUInt16BigEndian(msg[4..]);
        int an = BinaryPrimitives.ReadUInt16BigEndian(msg[6..]);
        int ns = BinaryPrimitives.ReadUInt16BigEndian(msg[8..]);
        int ar = BinaryPrimitives.ReadUInt16BigEndian(msg[10..]);
        int off = 12;
        for (int i = 0; i < qd; i++)
        {
            if (ReadName(msg, ref off) is null) return null;
            off += 4;
        }
        var list = new List<DnsRecord>();
        foreach (var (count, section) in new[] { (an, "answer"), (ns, "authority"), (ar, "additional") })
        {
            for (int i = 0; i < count; i++)
            {
                var name = ReadName(msg, ref off);
                if (name is null || off + 10 > msg.Length) return (flags & 0xF, (flags & 0x0400) != 0, (flags & 0x0200) != 0, list);
                ushort type = BinaryPrimitives.ReadUInt16BigEndian(msg[off..]);
                uint ttl = BinaryPrimitives.ReadUInt32BigEndian(msg[(off + 4)..]);
                ushort rdlen = BinaryPrimitives.ReadUInt16BigEndian(msg[(off + 8)..]);
                off += 10;
                if (off + rdlen > msg.Length) return (flags & 0xF, (flags & 0x0400) != 0, (flags & 0x0200) != 0, list);
                if (type != 41) // skip the EDNS OPT pseudo-record
                    list.Add(new DnsRecord(name, TypeName(type), ttl, Rdata(msg, off, rdlen, type), section));
                off += rdlen;
            }
        }
        return (flags & 0xF, (flags & 0x0400) != 0, (flags & 0x0200) != 0, list);
    }

    static string Rdata(ReadOnlySpan<byte> msg, int off, int len, ushort type)
    {
        var rd = msg.Slice(off, len);
        int p = off;
        switch (type)
        {
            case 1 when len == 4: return new IPAddress(rd).ToString();
            case 28 when len == 16: return new IPAddress(rd).ToString();
            case 2 or 5 or 12: return ReadName(msg, ref p) ?? "?";
            case 15 when len >= 3:
                p += 2;
                return $"{BinaryPrimitives.ReadUInt16BigEndian(rd)} {ReadName(msg, ref p)}";
            case 16:
            {
                var parts = new List<string>();
                int i = 0;
                while (i < rd.Length) { int n = rd[i++]; if (i + n > rd.Length) break; parts.Add(Encoding.UTF8.GetString(rd.Slice(i, n))); i += n; }
                return string.Concat(parts);
            }
            case 6:
            {
                var mname = ReadName(msg, ref p); var rname = ReadName(msg, ref p);
                if (mname is null || rname is null || p + 20 > off + len) break;
                var n = msg.Slice(p, 20).ToArray();
                uint U(int i) => BinaryPrimitives.ReadUInt32BigEndian(n.AsSpan(i * 4));
                return $"{mname} {rname} serial={U(0)} refresh={U(1)} retry={U(2)} expire={U(3)} minimum={U(4)}";
            }
            case 33 when len >= 7:
            {
                p += 6;
                return $"priority={BinaryPrimitives.ReadUInt16BigEndian(rd)} weight={BinaryPrimitives.ReadUInt16BigEndian(rd[2..])} port={BinaryPrimitives.ReadUInt16BigEndian(rd[4..])} target={ReadName(msg, ref p)}";
            }
            case 257 when len >= 2:
            {
                int tl = rd[1];
                if (2 + tl > len) break;
                return $"{rd[0]} {Encoding.ASCII.GetString(rd.Slice(2, tl))} \"{Encoding.UTF8.GetString(rd[(2 + tl)..])}\"";
            }
        }
        return Convert.ToHexString(rd);
    }

    /// <summary>Reads a (possibly compressed) domain name and advances offset past it.</summary>
    public static string? ReadName(ReadOnlySpan<byte> msg, ref int offset)
    {
        var labels = new List<string>();
        int pos = offset, hops = 0;
        bool jumped = false;
        while (pos < msg.Length && hops++ < 64)
        {
            byte len = msg[pos];
            if (len == 0)
            {
                if (!jumped) offset = pos + 1;
                return labels.Count == 0 ? "." : string.Join('.', labels);
            }
            if ((len & 0xC0) == 0xC0)
            {
                if (pos + 1 >= msg.Length) return null;
                if (!jumped) offset = pos + 2;
                pos = ((len & 0x3F) << 8) | msg[pos + 1];
                jumped = true;
                continue;
            }
            if (pos + 1 + len > msg.Length) return null;
            labels.Add(Encoding.ASCII.GetString(msg.Slice(pos + 1, len)));
            pos += 1 + len;
        }
        return null;
    }

    /// <summary>Plain-language notes for a finished lookup: what the answer means and common next steps.</summary>
    public static IEnumerable<string> Notes(DnsLookupResult r)
    {
        if (r.Error != null) { yield return r.Error; yield break; }
        if (r.Rcode != 0) { yield return $"{r.RcodeName}: {RcodeExplain(r.Rcode)}"; yield break; }
        var answers = r.Records.Where(x => x.Section == "answer").ToList();
        if (answers.Count == 0)
        {
            var soa = r.Records.FirstOrDefault(x => x.Type == "SOA");
            yield return Tr.T($"The name exists but has no {r.Type} record (NODATA).", $"الاسم موجود لكن لا يوجد له سجل {r.Type} (NODATA).");
            if (soa != null) yield return Tr.T($"Zone: {soa.Name}. Empty answers are cached for up to the SOA minimum.", $"المنطقة: {soa.Name}. الإجابات الفارغة تُخزَّن مؤقتًا حتى قيمة minimum في SOA.");
            yield break;
        }
        var cname = answers.FirstOrDefault(x => x.Type == "CNAME" && r.Type != "CNAME");
        if (cname != null) yield return Tr.T($"{cname.Name} is an alias (CNAME) of {cname.Value}; the final answer comes from that name.", $"{cname.Name} اسم مستعار (CNAME) لـ {cname.Value}؛ والإجابة النهائية تأتي من ذلك الاسم.");
        if (r.Type == "MX" && answers.Any(x => x.Type == "MX" && x.Value.EndsWith(" .")))
            yield return Tr.T("A null MX (\"0 .\") means this domain does not accept email (RFC 7505).", "سجل MX الفارغ (\"0 .\") يعني أن النطاق لا يستقبل بريدًا (RFC 7505).");
        if (r.Type == "CAA") yield return Tr.T("Only the certificate authorities listed in issue/issuewild may issue certificates for this name.", "فقط جهات الإصدار المذكورة في issue/issuewild يحق لها إصدار شهادات لهذا الاسم.");
        var minTtl = answers.Min(x => x.Ttl);
        yield return Tr.T($"Lowest TTL {minTtl} s: a change can take up to about {Ttl(minTtl)} to show on this resolver after its cache expires.",
                          $"أقل TTL هو {minTtl} ثانية: أي تغيير قد يستغرق حتى {Ttl(minTtl)} تقريبًا ليظهر على هذا المحلّل بعد انتهاء التخزين المؤقت.");
        if (!r.Authoritative) yield return Tr.T("Answer came from the resolver's cache or recursion (not authoritative).", "الإجابة من ذاكرة المحلّل أو بحثه التكراري (ليست من الخادم المسؤول عن النطاق).");
    }

    public static string Ttl(uint s) => s switch
    {
        < 120 => Tr.T($"{s} seconds", $"{s} ثانية"),
        < 7200 => Tr.T($"{s / 60} minutes", $"{s / 60} دقيقة"),
        < 172800 => Tr.T($"{s / 3600} hours", $"{s / 3600} ساعة"),
        _ => Tr.T($"{s / 86400} days", $"{s / 86400} يوم"),
    };

    public static string ToText(IEnumerable<DnsLookupResult> results)
    {
        var sb = new StringBuilder();
        foreach (var r in results)
        {
            sb.AppendLine($";; {r.Query} {r.Type} @{r.Server}  {r.RcodeName}  {r.Milliseconds} ms{(r.ViaTcp ? " (TCP)" : "")}{(r.Authoritative ? " aa" : "")}");
            foreach (var x in r.Records.Where(x => x.Section == "answer")) sb.AppendLine($"{x.Name}\t{x.Ttl}\t{x.Type}\t{x.Value}");
            foreach (var n in Notes(r)) sb.AppendLine("; " + n);
            sb.AppendLine();
        }
        return sb.ToString().TrimEnd();
    }
}
