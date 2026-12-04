using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using NetSecAtlas.Core;

namespace NetSecAtlas.Core.Tests;

/// <summary>Tests for the 2.4 tools: TLS Checker, Syslog Server and Windows Event ID Lookup.</summary>
public class V24ToolsTests
{
    public V24ToolsTests() { Tr.Ar = false; }

    // ---- TLS Checker ----

    [Theory]
    [InlineData("example.com", "example.com", 443)]
    [InlineData("https://Example.com/path?q=1", "example.com", 443)]
    [InlineData("mail.example.com:465", "mail.example.com", 465)]
    [InlineData("[2001:db8::1]:8443", "2001:db8::1", 8443)]
    public void TlsParsesTargets(string input, string host, int port)
    {
        var t = TlsCheck.ParseTarget(input);
        Assert.NotNull(t);
        Assert.Equal(host, t!.Value.Host);
        Assert.Equal(port, t.Value.Port);
    }

    [Fact]
    public void TlsRejectsEmptyTarget() => Assert.Null(TlsCheck.ParseTarget("  "));

    [Fact]
    public void TlsExplainsCommonChainErrors()
    {
        Assert.Equal(Level.Bad, TlsCheck.ExplainChainStatus(X509ChainStatusFlags.NotTimeValid)!.Level);
        Assert.Contains("intermediate", TlsCheck.ExplainChainStatus(X509ChainStatusFlags.PartialChain)!.Detail);
        Assert.Contains("self-signed", TlsCheck.ExplainChainStatus(X509ChainStatusFlags.UntrustedRoot)!.Detail);
        Assert.Null(TlsCheck.ExplainChainStatus(X509ChainStatusFlags.RevocationStatusUnknown));
    }

    [Fact]
    public void TlsExpiryAndKeyFindings()
    {
        var now = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        Assert.Equal(Level.Bad, TlsCheck.ExpiryFinding(now.AddDays(-3), now).Level);
        Assert.Equal(Level.Bad, TlsCheck.ExpiryFinding(now.AddDays(10), now).Level);
        Assert.Equal(Level.Warn, TlsCheck.ExpiryFinding(now.AddDays(25), now).Level);
        Assert.Equal(Level.Ok, TlsCheck.ExpiryFinding(now.AddDays(90), now).Level);
        Assert.Equal(Level.Bad, TlsCheck.KeyFinding("RSA 1024")!.Level);
        Assert.Equal(Level.Ok, TlsCheck.KeyFinding("RSA 2048")!.Level);
        Assert.Equal(Level.Ok, TlsCheck.KeyFinding("ECDSA 256")!.Level);
    }

    [Fact]
    public void TlsFlagsOldVersions()
    {
        var f = TlsCheck.ProtocolFindings([new("TLS 1.3", false, ""), new("TLS 1.2", true, ""), new("TLS 1.1", true, ""), new("TLS 1.0", false, "")]);
        Assert.Contains(f, x => x.Level == Level.Warn && x.Detail.Contains("TLS 1.1") && x.Detail.Contains("RFC 8996"));
        Assert.Contains(f, x => x.Title.Contains("TLS 1.2 only"));
        var none = TlsCheck.ProtocolFindings([new("TLS 1.3", false, ""), new("TLS 1.2", false, ""), new("TLS 1.1", false, ""), new("TLS 1.0", true, "")]);
        Assert.Contains(none, x => x.Level == Level.Bad);
    }

    [Fact]
    public async Task TlsReportsRefusedPort()
    {
        // Bind and release a port so nothing listens on it.
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); var port = ((IPEndPoint)l.LocalEndpoint).Port; l.Stop();
        var r = await TlsCheck.CheckAsync("127.0.0.1", port, TimeSpan.FromSeconds(5));
        Assert.False(r.Connected);
        Assert.Equal(Level.Bad, r.Overall);
        Assert.Contains(r.Findings, f => f.Title.Contains("Nothing is listening") || f.Title.Contains("Could not connect"));
    }

    [Fact]
    public async Task TlsReportsNonTlsPort()
    {
        // A plain TCP server that answers like HTTP and closes: the handshake must fail with a clear finding.
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); var port = ((IPEndPoint)l.LocalEndpoint).Port;
        var server = Task.Run(async () =>
        {
            for (int i = 0; i < 5; i++)
            {
                using var c = await l.AcceptTcpClientAsync();
                var s = c.GetStream();
                await s.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 400 Bad Request\r\nConnection: close\r\n\r\n"));
            }
        });
        var r = await TlsCheck.CheckAsync("127.0.0.1", port, TimeSpan.FromSeconds(5));
        l.Stop();
        Assert.False(r.Connected);
        Assert.Contains(r.Findings, f => f.Title.Contains("handshake failed"));
        Assert.Equal(4, r.Protocols.Count);
        Assert.All(r.Protocols, p => Assert.False(p.Supported));
    }

    // ---- Syslog ----

    [Fact]
    public void SyslogParsesRfc3164()
    {
        var m = Syslog.Parse("<34>Oct 11 22:14:15 mymachine su[230]: 'su root' failed for lonvick on /dev/pts/8", "10.0.0.5");
        Assert.Equal(4, m.Facility); // auth
        Assert.Equal(2, m.Severity); // crit
        Assert.Equal("auth", m.FacilityName);
        Assert.Equal("crit", m.SeverityName);
        Assert.Equal("mymachine", m.Host);
        Assert.Equal("su", m.App);
        Assert.Equal("230", m.ProcId);
        Assert.Equal("'su root' failed for lonvick on /dev/pts/8", m.Message);
        Assert.Equal("RFC 3164", m.Format);
        Assert.Equal("10.0.0.5", m.Source);
    }

    [Fact]
    public void SyslogParsesRfc5424WithStructuredData()
    {
        var raw = "<165>1 2003-10-11T22:14:15.003Z mymachine.example.com evntslog - ID47 [exampleSDID@32473 iut=\"3\" eventSource=\"Appl\\]ication\" eventID=\"1011\"][examplePriority@32473 class=\"high\"] An application event log entry...";
        var m = Syslog.Parse(raw);
        Assert.Equal(20, m.Facility); // local4
        Assert.Equal(5, m.Severity);  // notice
        Assert.Equal("RFC 5424", m.Format);
        Assert.Equal("2003-10-11T22:14:15.003Z", m.Timestamp);
        Assert.Equal("mymachine.example.com", m.Host);
        Assert.Equal("evntslog", m.App);
        Assert.Equal("", m.ProcId);
        Assert.Equal("ID47", m.MsgId);
        Assert.StartsWith("[exampleSDID@32473", m.StructuredData);
        Assert.EndsWith("class=\"high\"]", m.StructuredData);
        Assert.Equal("An application event log entry...", m.Message);
    }

    [Fact]
    public void SyslogKeepsUnknownFormatsAsText()
    {
        var m = Syslog.Parse("<189>123: *Mar  1 00:00:12.345: %SYS-5-CONFIG_I: Configured from console");
        Assert.Equal(23, m.Facility); Assert.Equal(5, m.Severity);
        Assert.Contains("%SYS-5-CONFIG_I", m.Message);
        var n = Syslog.Parse("plain text without priority");
        Assert.Null(n.Facility);
        Assert.Equal("plain text without priority", n.Message);
    }

    [Fact]
    public void SyslogBuildsAndRoundTrips()
    {
        var b = Syslog.Build3164(16, 6, "pc-01", "atlas", "hello", new DateTime(2026, 3, 5, 9, 7, 1));
        Assert.Equal("<134>Mar  5 09:07:01 pc-01 atlas: hello", b);
        var p = Syslog.Parse(b);
        Assert.Equal("local0", p.FacilityName); Assert.Equal("info", p.SeverityName); Assert.Equal("hello", p.Message); Assert.Equal("atlas", p.App);
        var c = Syslog.Build5424(1, 3, "pc-01", "atlas", "", "TEST", "boom", new DateTimeOffset(2026, 3, 5, 9, 7, 1, TimeSpan.Zero));
        var q = Syslog.Parse(c);
        Assert.Equal("RFC 5424", q.Format); Assert.Equal("TEST", q.MsgId); Assert.Equal("boom", q.Message); Assert.Equal("err", q.SeverityName);
    }

    [Fact]
    public void TcpFramerHandlesOctetCountingAndLines()
    {
        var f = new SyslogTcpFramer();
        var a = Encoding.UTF8.GetBytes("<13>hi");
        var stream = Encoding.ASCII.GetBytes($"{a.Length} ").Concat(a).Concat(Encoding.ASCII.GetBytes("<14>line one\n<14>line two\r\n<14>par")).ToArray();
        var got = new List<string>();
        // feed one byte at a time to test buffering
        foreach (var b in stream) got.AddRange(f.Push(new[] { b }));
        Assert.Equal(new[] { "<13>hi", "<14>line one", "<14>line two" }, got);
        Assert.Equal("<14>par", f.Flush());
    }

    [Fact]
    public async Task SyslogServerReceivesUdpAndTcpOnLoopback()
    {
        await using var server = new SyslogServer();
        var got = new List<SyslogMessage>();
        server.Received += m => { lock (got) got.Add(m); };
        server.Start(IPAddress.Loopback, 0, udp: true, tcp: true);
        Assert.True(server.Port > 0);
        await Syslog.SendAsync("127.0.0.1", server.Port, Syslog.Build3164(1, 4, "test", "udp-app", "over udp", DateTime.Now), tcp: false);
        await Syslog.SendAsync("127.0.0.1", server.Port, Syslog.Build5424(1, 4, "test", "tcp-app", "", "", "over tcp", DateTimeOffset.Now), tcp: true);
        for (int i = 0; i < 50 && got.Count < 2; i++) await Task.Delay(100);
        lock (got)
        {
            Assert.Contains(got, m => m.Transport == "UDP" && m.App == "udp-app" && m.Message == "over udp" && m.Source == "127.0.0.1");
            Assert.Contains(got, m => m.Transport == "TCP" && m.App == "tcp-app" && m.Message == "over tcp");
        }
        await server.StopAsync();
        Assert.False(server.Running);
    }

    // ---- Windows Event ID Lookup ----

    [Fact]
    public void EventsSearchByIdAndWords()
    {
        Assert.Equal(4740, Assert.Single(SecurityEvents.Search("4740")).Id);
        Assert.Equal(new[] { 4624, 4625 }, SecurityEvents.Search("4624, 4625").Select(e => e.Id).ToArray());
        Assert.Contains(SecurityEvents.Search("locked out"), e => e.Id == 4740);
        Assert.Contains(SecurityEvents.Search("kerberos"), e => e.Id == 4769);
        Assert.Equal(SecurityEvents.All.Length, SecurityEvents.Search("").Count);
        Assert.Equal(SecurityEvents.All.Length, SecurityEvents.All.Select(e => (e.Id, e.Log)).Distinct().Count());
    }

    [Fact]
    public void EventsDecodeXml4625()
    {
        const string xml = """
            <Event><System><EventID>4625</EventID></System><EventData>
            <Data Name="TargetUserName">alice</Data><Data Name="Status">0xc000006d</Data><Data Name="SubStatus">0xc000006a</Data>
            <Data Name="LogonType">10</Data><Data Name="IpAddress">203.0.113.7</Data></EventData></Event>
            """;
        var (id, fields) = SecurityEvents.Decode(xml);
        Assert.Equal(4625, id);
        Assert.Contains(fields, f => f.Name == "SubStatus" && f.Value == "0xC000006A" && f.Meaning.Contains("password is wrong"));
        Assert.Contains(fields, f => f.Name == "LogonType" && f.Meaning.Contains("Remote Desktop"));
        Assert.Contains(fields, f => f.Name == "IpAddress" && f.Value == "203.0.113.7");
        Assert.Contains("An account failed to log on", SecurityEvents.Explain(xml));
    }

    [Fact]
    public void EventsDecodeKerberosText()
    {
        const string text = "Log Name:      Security\nEvent ID:      4769\nService Name:\tsql-svc\nTicket Encryption Type:\t0x17\nFailure Code:\t0x0\n";
        var (id, fields) = SecurityEvents.Decode(text);
        Assert.Equal(4769, id);
        Assert.Contains(fields, f => f.Name == "Ticket Encryption Type" && f.Meaning.StartsWith("RC4-HMAC") && f.Meaning.Contains("Kerberoasting"));
        Assert.Contains(fields, f => f.Name == "Failure Code" && f.Meaning.StartsWith("KDC_ERR_NONE"));
        Assert.Contains(fields, f => f.Name == "Service Name" && f.Value == "sql-svc");

        var (id2, f2) = SecurityEvents.Decode("Event ID: 4771\nFailure Code: 0x18\n");
        Assert.Equal(4771, id2);
        Assert.Contains(f2, f => f.Meaning.Contains("KDC_ERR_PREAUTH_FAILED"));
    }

    [Fact]
    public void EventsBareIdAndArabic()
    {
        Tr.Ar = true;
        try { Assert.Contains("تم قفل حساب مستخدم", SecurityEvents.Explain("4740")); }
        finally { Tr.Ar = false; }
        Assert.Contains("No event ID found", SecurityEvents.Explain("hello"));
    }

    [Fact]
    public void CommonPortsCoverSyslogVpnAndDirectoryPorts()
    {
        foreach (var p in new[] { 514, 601, 6514, 647, 4500, 1194, 51820, 3268, 5985 })
            Assert.Single(CommonPorts.Search(p.ToString()));
        Assert.Equal(CommonPorts.All.Length, CommonPorts.All.Select(p => p.Port).Distinct().Count());
        Assert.Contains(CommonPorts.Search("syslog"), p => p.Port == 6514);
    }
}
