using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace NetSecAtlas.Core;

public sealed record SyslogMessage(DateTime Received, string Source, string Transport, int? Facility, int? Severity, string Timestamp,
    string Host, string App, string ProcId, string MsgId, string StructuredData, string Message, string Format, string Raw)
{
    public string FacilityName => Facility is { } f ? Syslog.FacilityName(f) : "";
    public string SeverityName => Severity is { } s ? Syslog.SeverityName(s) : "";
}

/// <summary>Syslog parsing (RFC 3164 and RFC 5424), TCP framing (RFC 6587) and message building for the test sender.</summary>
public static partial class Syslog
{
    static readonly string[] Facilities =
    [
        "kern", "user", "mail", "daemon", "auth", "syslog", "lpr", "news", "uucp", "cron", "authpriv", "ftp", "ntp", "audit", "alert", "clock",
        "local0", "local1", "local2", "local3", "local4", "local5", "local6", "local7",
    ];
    static readonly string[] Severities = ["emerg", "alert", "crit", "err", "warning", "notice", "info", "debug"];

    public static string FacilityName(int f) => f >= 0 && f < Facilities.Length ? Facilities[f] : f.ToString(CultureInfo.InvariantCulture);
    public static string SeverityName(int s) => s >= 0 && s < Severities.Length ? Severities[s] : s.ToString(CultureInfo.InvariantCulture);
    public static IReadOnlyList<string> SeverityNames => Severities;
    public static IReadOnlyList<string> FacilityNames => Facilities;

    [GeneratedRegex(@"^<(\d{1,3})>")]
    private static partial Regex PriRx();
    [GeneratedRegex(@"^([A-Z][a-z]{2} [ \d]\d \d\d:\d\d:\d\d(?:\.\d+)?) (\S+) ?(.*)$", RegexOptions.Singleline)]
    private static partial Regex Bsd();
    [GeneratedRegex(@"^([^:\[\s]{1,48})(?:\[([^\]]{0,32})\])?: ?(.*)$", RegexOptions.Singleline)]
    private static partial Regex Tag();

    /// <summary>Parses one syslog message. Never throws: anything unrecognised is kept as the message text.</summary>
    public static SyslogMessage Parse(string raw, string source = "", DateTime? received = null, string transport = "UDP")
    {
        var when = received ?? DateTime.Now;
        raw = raw.TrimEnd('\r', '\n', '\0');
        int? fac = null, sev = null;
        var rest = raw;
        var m = PriRx().Match(raw);
        if (m.Success && int.TryParse(m.Groups[1].Value, out var pri) && pri <= 191)
        {
            fac = pri / 8; sev = pri % 8;
            rest = raw[m.Length..];
        }
        if (fac != null && rest.StartsWith("1 ", StringComparison.Ordinal))
        {
            // RFC 5424: VERSION SP TIMESTAMP SP HOSTNAME SP APP-NAME SP PROCID SP MSGID SP STRUCTURED-DATA [SP MSG]
            var p = rest[2..];
            string Next() { var i = p.IndexOf(' '); string v; if (i < 0) { v = p; p = ""; } else { v = p[..i]; p = p[(i + 1)..]; } return v == "-" ? "" : v; }
            var ts = Next(); var host = Next(); var app = Next(); var proc = Next(); var msgId = Next();
            var sd = ReadStructuredData(ref p);
            var msg = p.StartsWith('\uFEFF') ? p[1..] : p;
            return new(when, source, transport, fac, sev, ts, host, app, proc, msgId, sd, msg, "RFC 5424", raw);
        }
        var b = Bsd().Match(rest);
        if (b.Success)
        {
            string app = "", proc = "", msg = b.Groups[3].Value;
            var t = Tag().Match(msg);
            if (t.Success) { app = t.Groups[1].Value; proc = t.Groups[2].Value; msg = t.Groups[3].Value; }
            return new(when, source, transport, fac, sev, b.Groups[1].Value, b.Groups[2].Value, app, proc, "", "", msg, "RFC 3164", raw);
        }
        return new(when, source, transport, fac, sev, "", "", "", "", "", "", rest.TrimStart(), fac == null ? Tr.T("no priority", "بدون أولوية") : Tr.T("free text", "نص حر"), raw);
    }

    /// <summary>Reads "-" or one or more [id param="value"] elements (with \" \] \\ escapes) from the start of p.</summary>
    static string ReadStructuredData(ref string p)
    {
        if (p.StartsWith('-')) { p = p.Length > 1 ? p[2..] : ""; return ""; }
        if (!p.StartsWith('[')) return "";
        int i = 0; bool inQuote = false;
        while (i < p.Length)
        {
            char c = p[i];
            if (c == '\\' && inQuote && i + 1 < p.Length) { i += 2; continue; }
            if (c == '"') inQuote = !inQuote;
            else if (c == ']' && !inQuote && (i + 1 >= p.Length || p[i + 1] != '[')) { i++; break; }
            i++;
        }
        var sd = p[..i];
        p = i < p.Length ? p[i..].TrimStart(' ') : "";
        return sd;
    }

    public static int Pri(int facility, int severity) => Math.Clamp(facility, 0, 23) * 8 + Math.Clamp(severity, 0, 7);

    public static string Build3164(int facility, int severity, string host, string app, string message, DateTime local)
    {
        var ts = local.ToString("MMM", CultureInfo.InvariantCulture) + " " + local.Day.ToString(CultureInfo.InvariantCulture).PadLeft(2) + local.ToString(" HH:mm:ss", CultureInfo.InvariantCulture);
        return $"<{Pri(facility, severity)}>{ts} {Clean(host)} {Clean(app)}: {message}";
    }

    public static string Build5424(int facility, int severity, string host, string app, string procId, string msgId, string message, DateTimeOffset time)
        => $"<{Pri(facility, severity)}>1 {time.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz", CultureInfo.InvariantCulture)} {Nil(host)} {Nil(app)} {Nil(procId)} {Nil(msgId)} - {message}";

    static string Clean(string s) { s = (s ?? "").Trim().Replace(' ', '_'); return s.Length == 0 ? "-" : s; }
    static string Nil(string s) => string.IsNullOrWhiteSpace(s) ? "-" : Clean(s);

    public static string ToCsv(IEnumerable<SyslogMessage> rows) => Csv.Build(
        ["received", "source", "transport", "facility", "severity", "timestamp", "host", "app", "procid", "msgid", "message", "raw"],
        rows.Select(r => new[] { r.Received.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), r.Source, r.Transport, r.FacilityName, r.SeverityName, r.Timestamp, r.Host, r.App, r.ProcId, r.MsgId, r.Message, r.Raw }));

    public static async Task SendAsync(string host, int port, string message, bool tcp, CancellationToken ct = default)
    {
        var bytes = Encoding.UTF8.GetBytes(message);
        if (!tcp)
        {
            using var udp = new UdpClient(host.Contains(':') ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork);
            if (IPAddress.TryParse(host, out var ip)) await udp.SendAsync(bytes, new IPEndPoint(ip, port), ct).ConfigureAwait(false);
            else
            {
                var addr = (await Dns.GetHostAddressesAsync(host, ct).ConfigureAwait(false)).First(a => a.AddressFamily == AddressFamily.InterNetwork);
                await udp.SendAsync(bytes, new IPEndPoint(addr, port), ct).ConfigureAwait(false);
            }
            return;
        }
        using var client = new TcpClient();
        await client.ConnectAsync(host, port, ct).ConfigureAwait(false);
        var framed = Encoding.ASCII.GetBytes(bytes.Length.ToString(CultureInfo.InvariantCulture) + " ").Concat(bytes).ToArray(); // RFC 6587 octet counting
        await client.GetStream().WriteAsync(framed, ct).ConfigureAwait(false);
    }
}

/// <summary>Splits a TCP syslog byte stream into messages: octet counting ("LEN SP MSG") or LF/NUL-terminated lines (RFC 6587).</summary>
public sealed class SyslogTcpFramer
{
    readonly List<byte> _buf = new();
    public const int MaxMessage = 64 * 1024;

    public IEnumerable<string> Push(ReadOnlySpan<byte> data)
    {
        _buf.AddRange(data.ToArray());
        var output = new List<string>();
        while (_buf.Count > 0)
        {
            int digits = 0;
            while (digits < _buf.Count && digits < 6 && _buf[digits] >= (byte)'0' && _buf[digits] <= (byte)'9') digits++;
            if (digits > 0 && digits < _buf.Count && _buf[digits] == (byte)' ' && _buf[0] != (byte)'0')
            {
                var len = int.Parse(Encoding.ASCII.GetString(_buf.GetRange(0, digits).ToArray()), CultureInfo.InvariantCulture);
                if (len <= MaxMessage)
                {
                    if (_buf.Count < digits + 1 + len) break; // wait for the rest
                    output.Add(Encoding.UTF8.GetString(_buf.GetRange(digits + 1, len).ToArray()));
                    _buf.RemoveRange(0, digits + 1 + len);
                    continue;
                }
            }
            else if (digits == _buf.Count && digits < 6) break; // only digits so far: could be a length prefix
            int end = _buf.FindIndex(x => x == (byte)'\n' || x == 0);
            if (end < 0)
            {
                if (_buf.Count > MaxMessage) { output.Add(Encoding.UTF8.GetString(_buf.ToArray())); _buf.Clear(); }
                break;
            }
            var line = Encoding.UTF8.GetString(_buf.GetRange(0, end).ToArray()).TrimEnd('\r');
            _buf.RemoveRange(0, end + 1);
            if (line.Length > 0) output.Add(line);
        }
        return output;
    }

    /// <summary>Whatever is left when the connection closes (a last line without LF).</summary>
    public string? Flush()
    {
        if (_buf.Count == 0) return null;
        var s = Encoding.UTF8.GetString(_buf.ToArray()).TrimEnd('\r', '\n', '\0');
        _buf.Clear();
        return s.Length > 0 ? s : null;
    }
}

/// <summary>A small syslog receiver: UDP and/or TCP on one port. Raises Received on a thread-pool thread.</summary>
public sealed class SyslogServer : IAsyncDisposable
{
    CancellationTokenSource? _cts;
    UdpClient? _udp;
    TcpListener? _tcp;
    readonly List<Task> _loops = new();
    public event Action<SyslogMessage>? Received;
    public event Action<string>? Error;
    public bool Running => _cts != null;
    public int Port { get; private set; }
    public long Count;

    public void Start(IPAddress bind, int port, bool udp, bool tcp)
    {
        if (Running) throw new InvalidOperationException("already running");
        if (!udp && !tcp) throw new ArgumentException(Tr.T("Choose UDP, TCP or both.", "اختر UDP أو TCP أو كليهما."));
        var cts = new CancellationTokenSource();
        try
        {
            if (udp)
            {
                _udp = new UdpClient(new IPEndPoint(bind, port));
                port = ((IPEndPoint)_udp.Client.LocalEndPoint!).Port;
            }
            if (tcp)
            {
                _tcp = new TcpListener(bind, port);
                _tcp.Start();
                port = ((IPEndPoint)_tcp.LocalEndpoint).Port;
            }
        }
        catch
        {
            _udp?.Dispose(); _udp = null; _tcp?.Stop(); _tcp = null; cts.Dispose();
            throw;
        }
        Port = port; _cts = cts;
        if (_udp != null) _loops.Add(Task.Run(() => UdpLoop(_udp, cts.Token)));
        if (_tcp != null) _loops.Add(Task.Run(() => TcpLoop(_tcp, cts.Token)));
    }

    async Task UdpLoop(UdpClient udp, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var r = await udp.ReceiveAsync(ct).ConfigureAwait(false);
                Raise(Syslog.Parse(Encoding.UTF8.GetString(r.Buffer), r.RemoteEndPoint.Address.ToString(), DateTime.Now, "UDP"));
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionReset) { } // ICMP port unreachable from an earlier send
            catch (Exception ex) { Error?.Invoke(ex.Message); }
        }
    }

    async Task TcpLoop(TcpListener listener, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient client;
            try { client = await listener.AcceptTcpClientAsync(ct).ConfigureAwait(false); }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (Exception ex) { Error?.Invoke(ex.Message); continue; }
            _ = Task.Run(async () =>
            {
                using var c = client;
                var src = (c.Client.RemoteEndPoint as IPEndPoint)?.Address.ToString() ?? "";
                var framer = new SyslogTcpFramer();
                var buf = new byte[8192];
                try
                {
                    var s = c.GetStream();
                    int n;
                    while ((n = await s.ReadAsync(buf, ct).ConfigureAwait(false)) > 0)
                        foreach (var msg in framer.Push(buf.AsSpan(0, n))) Raise(Syslog.Parse(msg, src, DateTime.Now, "TCP"));
                    if (framer.Flush() is { } last) Raise(Syslog.Parse(last, src, DateTime.Now, "TCP"));
                }
                catch (OperationCanceledException) { }
                catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException) { }
            }, ct);
        }
    }

    void Raise(SyslogMessage m) { Interlocked.Increment(ref Count); Received?.Invoke(m); }

    public async Task StopAsync()
    {
        var cts = _cts;
        if (cts == null) return;
        _cts = null;
        cts.Cancel();
        _udp?.Dispose(); _udp = null;
        _tcp?.Stop(); _tcp = null;
        try { await Task.WhenAll(_loops).WaitAsync(TimeSpan.FromSeconds(3)).ConfigureAwait(false); } catch { }
        _loops.Clear();
        cts.Dispose();
    }

    public async ValueTask DisposeAsync() => await StopAsync().ConfigureAwait(false);
}
