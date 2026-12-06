using NetSecAtlas.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace NetSecAtlasTools.UiTests;

[Collection("app")]
[TestCaseOrderer("NetSecAtlasTools.UiTests.NameOrderer", "NetSecAtlasTools.UiTests")]
public class UiTests(AppFixture f)
{
    // id, sample timeout (s). Order = navigation order.
    static TheoryData<string, int> BaseTools => new()
    {
        { "healthcheck", 90 }, { "hashchecker", 120 }, { "passwordcheck", 60 }, { "wificheck", 30 },
        { "reputation", 120 }, { "startup", 30 }, { "wifiqr", 20 },
        { "netdoctor", 180 }, { "pingmonitor", 60 }, { "dnsbench", 240 }, { "portcheck", 90 },
        { "subnet", 20 }, { "vlsm", 20 }, { "range", 20 }, { "ipconvert", 20 }, { "mac", 20 },
        { "rdap", 60 }, { "publicip", 60 }, { "traceroute", 90 }, { "dnslookup", 90 }, { "ipconflict", 90 },
        { "tlscheck", 120 }, { "syslogserver", 30 },
        { "lockouttracer", 30 }, { "certexpiry", 120 }, { "headeranalyzer", 20 }, { "certdecode", 20 },
        { "spf-record-analyzer", 20 }, { "dmarc-record-analyzer", 20 }, { "dkim-record-checker", 20 }, { "eventid", 20 },
        { "encoding", 20 }, { "timestamp", 20 }, { "jwt", 20 }, { "regex", 20 },
    };

    public static TheoryData<string, int> Tools
    {
        get
        {
            var all = BaseTools;
            foreach (var tool in OfflineCatalog.All) all.Add(tool.Id, 20);
            return all;
        }
    }

    [Fact]
    public void T00_LaunchesWithAllToolsInNavigation()
    {
        Assert.True(f.Alive);
        Assert.Contains("NetSec Atlas Tools", f.Main.Title);
        foreach (var id in Tools.Select(t => (string)t[0])) Assert.NotNull(f.Find("nav-" + id));
        Assert.NotNull(f.Find("open-subnet")); // home page cards
        Assert.Equal($"{Tools.Count()} tools", f.Wait("catalog-count").Name);
        f.Capture("home-en");
    }

    [Theory]
    [MemberData(nameof(Tools))]
    public void T10_EachToolRunsItsSample(string id, int timeout)
    {
        f.Open(id);
        var state = f.RunSample(timeout);
        Assert.True(f.Alive, $"{id}: app exited");
        Assert.True(state == "done", $"{id}: state '{state}', status '{f.Status}'");
        var page = f.Find("page-" + id)!;
        // Every tool must show an output: a result element or a filled table.
        var result = f.Find("result", page);
        var grids = page.FindAllDescendants(f.Cf.ByControlType(ControlType.DataGrid));
        bool hasRows = grids.Any(g => g.AsGrid().RowCount > 0);
        Assert.True(result != null || hasRows, $"{id}: no result element or table rows after the sample. Status: {f.Status}");
        if (OfflineCatalog.All.FirstOrDefault(t => t.Id == id) is { } offline)
            Assert.Contains(offline.Expected, f.ResultText(), StringComparison.Ordinal);
        f.Capture(id + "-en");
    }

    [Theory]
    [InlineData("subnet", "172.16.5.4/20", null, new[] { "172.16.0.0/20", "255.255.240.0", "172.16.15.255", "4,094" })]
    [InlineData("vlsm", "192.168.0.0/24", "A 100\nB 50\nC 2", new[] { "192.168.0.0/25", "192.168.0.128/26", "192.168.0.192/30" })]
    [InlineData("range", "10.0.0.0 - 10.0.1.255", null, new[] { "10.0.0.0/23" })]
    [InlineData("ipconvert", "192.168.1.1", null, new[] { "3232235777", "0xC0A80101" })]
    [InlineData("mac", "08-00-27-11-22-33", null, new[] { "Oracle VirtualBox" })]
    [InlineData("encoding", "hello", null, new[] { "aGVsbG8=" })]
    [InlineData("timestamp", "0", null, new[] { "1970-01-01 00:00:00" })]
    public void T20_CalculatorsGiveCorrectAnswers(string id, string input, string? input2, string[] expected)
    {
        f.Open(id);
        f.SetText("input", input);
        if (input2 != null) f.SetText("input2", input2);
        f.Click("run");
        var text = "";
        FlaUI.Core.Tools.Retry.WhileFalse(() => expected.All((text = f.ResultText()).Contains), TimeSpan.FromSeconds(10));
        foreach (var e in expected) Assert.Contains(e, text);
    }

    [Fact]
    public void T25_NewOfflineToolsGiveCorrectAnswers()
    {
        const string jwt = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZGEiLCJuYW1lIjoiTmV0U2VjIEF0bGFzIiwiaWF0IjoxNzY0MjQwMDAwLCJleHAiOjQwNzA5MTg4MDB9.c2ln";
        f.Open("jwt");
        f.SetText("input", jwt);
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("HS256"), TimeSpan.FromSeconds(10));
        var jwtText = f.ResultText();
        Assert.Contains("HS256", jwtText);
        Assert.Contains("NetSec Atlas", jwtText);
        Assert.Contains("not verified", jwtText, StringComparison.OrdinalIgnoreCase);

        f.Open("regex");
        f.SetText("input", @"\b(?<ip>(?:\d{1,3}\.){3}\d{1,3})\b");
        f.SetText("input2", "gateway 192.168.1.1");
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("192.168.1.1"), TimeSpan.FromSeconds(10));
        Assert.Contains("192.168.1.1", f.ResultText());

        f.Open("wifiqr");
        f.SetText("input", "Guest-Office");
        f.SetText("input2", "Correct-Horse-Battery");
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("WIFI:"), TimeSpan.FromSeconds(10));
        Assert.Contains("WIFI:T:WPA;S:Guest-Office;", f.ResultText());
    }

    [Fact]
    public void T26_SpfAndDmarcExplainSampleRecords()
    {
        f.Open("spf-record-analyzer");
        f.SetText("input", "v=spf1 include:_spf.google.com ip4:192.0.2.0/24 -all");
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("192.0.2.0/24"), TimeSpan.FromSeconds(10));
        var spf = f.ResultText();
        Assert.Contains("_spf.google.com", spf);
        Assert.Contains("Fail", spf);

        f.Open("dmarc-record-analyzer");
        f.SetText("input", "v=DMARC1; p=reject; rua=mailto:dmarc@example.com; adkim=s");
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("p=reject"), TimeSpan.FromSeconds(10));
        var dmarc = f.ResultText();
        Assert.Contains("mailto:dmarc@example.com", dmarc);
        Assert.Contains("reject", dmarc, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void T27_DkimDnsLookupAndIpConflict()
    {
        f.Open("dkim-record-checker");
        f.SetText("input", "v=DKIM1; k=rsa; h=sha1; p=MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQC/O8tyfDEe7DKMrQ6TmhCX31ab99xJTI9XG5AKtYo8CaLddE/nze4iEQLAGjKIY0aCk/QWbqrOpunKWGwWPeF2qsQ1O7poxBppb8E6lvarcrnhh61mcg18tXiTeNNSBmw+NvE1wvFM/4jQzMUuwVewtRayQbt/ue98ioo/vEFPRwIDAQAB");
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("1024"), TimeSpan.FromSeconds(10));
        var dkim = f.ResultText();
        Assert.Contains("RSA 1024-bit", dkim);
        Assert.Contains("RFC 8301", dkim);

        // Live lookup on the CI runner: example.com A via Cloudflare (the default server) must give NOERROR and an A record.
        f.Open("dnslookup");
        f.SetText("input", "example.com");
        f.Wait("type").AsComboBox().Select(1); // A
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("NOERROR"), TimeSpan.FromSeconds(30));
        var dns = f.ResultText();
        Assert.Contains("example.com A @1.1.1.1  NOERROR", dns);
        Assert.Matches(@"example\.com\t\d+\tA\t\d+\.\d+\.\d+\.\d+", dns);

        f.SetText("input", "8.8.8.8");
        f.Wait("type").AsComboBox().Select(10); // PTR
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("dns.google"), TimeSpan.FromSeconds(30));
        Assert.Contains("8.8.8.8.in-addr.arpa", f.ResultText());

        f.Open("ipconflict");
        f.Click("scan");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.Status.Contains("IPv4 address"), TimeSpan.FromSeconds(30));
        Assert.Contains("conflict event", f.Status);
        f.SetText("input", "127.0.0.1");
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("ping:"), TimeSpan.FromSeconds(30));
        Assert.Contains("127.0.0.1", f.ResultText());
    }

    [Fact]
    public void T28_SidebarKeepsItsScrollPositionWhenAToolIsChosen()
    {
        // 2.2 bug: every click rebuilt the window and the sidebar jumped back to the top.
        var nav = f.Wait("nav");
        var scroll = nav.Patterns.Scroll.Pattern;
        Assert.True(scroll.VerticallyScrollable.Value, "the sidebar should need scrolling at the default window size");
        scroll.SetScrollPercent(-1, 100);
        FlaUI.Core.Tools.Retry.WhileFalse(() => scroll.VerticalScrollPercent.Value > 99, TimeSpan.FromSeconds(5));
        foreach (var id in OfflineCatalog.LocalFiles.TakeLast(3).Reverse().Select(t => t.Id))
        {
            var row = f.Wait("nav-" + id);
            var bounds = row.BoundingRectangle;
            var viewport = nav.BoundingRectangle;
            Assert.True(bounds.Height > 0 && bounds.Top >= viewport.Top && bounds.Bottom <= viewport.Bottom,
                $"{id} must be visible before the click");
            var offsetBefore = scroll.VerticalScrollPercent.Value;
            // A real mouse click is what users do (2.2 jumped to the top on every click). The Windows ARM64 CI runner
            // sometimes drops synthetic mouse input, so fall back to UI Automation selection, which runs the same
            // SelectionChanged path, and still check the scroll offset and the row position below.
            f.Main.SetForeground();
            row.Click();
            if (!FlaUI.Core.Tools.Retry.WhileFalse(() => f.Find("page-" + id) != null, TimeSpan.FromSeconds(5)).Result)
            {
                Console.WriteLine($"T28: mouse click on {id} did not register on this runner; selecting through UI Automation instead.");
                row.AsListBoxItem().Select();
                FlaUI.Core.Tools.Retry.WhileFalse(() => f.Find("page-" + id) != null, TimeSpan.FromSeconds(10));
            }
            Assert.NotNull(f.Find("page-" + id));
            Thread.Sleep(250); // allow deferred WPF layout/scroll requests to run
            var offsetAfter = scroll.VerticalScrollPercent.Value;
            Assert.InRange(Math.Abs(offsetAfter - offsetBefore), 0.0, 0.1);
            Assert.InRange(Math.Abs(row.BoundingRectangle.Top - bounds.Top), 0, 2);
        }
        f.Capture("sidebar-kept");

        // A tool's own page keeps its position after an action rebuilds it (the rebuilt page has a new scroll viewer, so look it up again).
        f.Open("dkim-record-checker");
        FlaUI.Core.Patterns.IScrollPattern? PageScroll() =>
            f.Find("page-dkim-record-checker")?.FindAllDescendants(f.Cf.ByControlType(ControlType.Pane))
                .Select(p => p.Patterns.Scroll.PatternOrDefault).FirstOrDefault(p => p is { VerticallyScrollable.Value: true });
        var before = PageScroll();
        if (before != null)
        {
            before.SetScrollPercent(-1, 100);
            Thread.Sleep(300);
            f.Click("run");
            Thread.Sleep(1000);
            var after = PageScroll();
            Assert.NotNull(after);
            Assert.True(after!.VerticalScrollPercent.Value > 50, $"the tool page jumped to {after.VerticalScrollPercent.Value:0}% after an action");
        }
        else Console.WriteLine("dkim page fits the window; page-scroll check skipped");
    }

    [Fact]
    public void T28b_SearchFindsAUtilityAndRestoresTheFullList()
    {
        try
        {
            f.SetText("tool-search", "pe-file-architecture");
            FlaUI.Core.Tools.Retry.WhileFalse(() => f.Wait("tool-search-count").Name == "1 tool", TimeSpan.FromSeconds(5));
            Assert.Equal("1 tool", f.Wait("tool-search-count").Name);
            f.Open("pe-file-architecture");
            Assert.Equal("Windows Executable Architecture", f.ToolTitle);
            Assert.Equal("done", f.RunSample(20));
            Assert.Contains("x64", f.ResultText());
        }
        finally { f.SetText("tool-search", ""); }
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.Wait("tool-search-count").Name == $"{Tools.Count()} tools", TimeSpan.FromSeconds(5));
        Assert.Equal($"{Tools.Count()} tools", f.Wait("tool-search-count").Name);
    }

    [Fact]
    public void T29_TlsCheckerSyslogServerAndEventIds()
    {
        // TLS Checker against a real site from the CI runner.
        f.Open("tlscheck");
        f.SetText("input", "example.com");
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("Versions:"), TimeSpan.FromSeconds(60));
        var tls = f.ResultText();
        Assert.Contains("TLS check: example.com:443", tls);
        Assert.Contains("The name matches", tls);
        Assert.Contains("TLS 1.2: yes", tls);
        f.Capture("tlscheck-example");

        // Syslog Server: listen on loopback, send a message from the page's own sender over TCP, see it in the table.
        f.Open("syslogserver");
        if (f.Find("stop") != null) { f.Click("stop"); f.Wait("start"); }
        f.SetText("port", "5515");
        f.Wait("bind").AsComboBox().Select(0);
        var tcp = f.Wait("tcp").AsCheckBox();
        if (tcp.IsChecked != true) tcp.Toggle();
        f.Click("start");
        f.Wait("stop");
        Assert.Contains("5515", f.Status);
        f.SetText("send-host", "127.0.0.1:5515");
        f.SetText("send-text", "ui-test-syslog-42");
        f.Click("send");
        FlaUI.Core.Tools.Retry.WhileNull(() => f.Main.FindFirstDescendant(f.Cf.ByName("ui-test-syslog-42")), TimeSpan.FromSeconds(10));
        Assert.NotNull(f.Main.FindFirstDescendant(f.Cf.ByName("ui-test-syslog-42")));
        f.Capture("syslogserver-received");
        f.Click("stop");
        f.Wait("start");

        // Event ID decoder with Event Viewer XML.
        f.Open("eventid");
        f.SetText("input", "<Event><System><EventID>4625</EventID></System><EventData><Data Name=\"Status\">0xc000006d</Data><Data Name=\"SubStatus\">0xc0000234</Data><Data Name=\"LogonType\">10</Data></EventData></Event>");
        f.Click("run");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText().Contains("4625"), TimeSpan.FromSeconds(10));
        var ev = f.ResultText();
        Assert.Contains("An account failed to log on", ev);
        Assert.Contains("The account is locked out", ev);
        Assert.Contains("Remote Desktop", ev);
    }

    [Fact]
    public void T21_EncodingDecodesBack()
    {
        f.Open("encoding");
        f.SetText("input", "aGVsbG8gd29ybGQ=");
        f.Click("b64-decode");
        Assert.Equal("hello world", f.ResultText());
        f.SetText("input", "68 69");
        f.Click("hex-decode");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ResultText() == "hi", TimeSpan.FromSeconds(5));
        Assert.Equal("hi", f.ResultText());
    }

    [Fact]
    public void T22_TextHashAndPasswordGenerator()
    {
        f.Open("hashchecker");
        f.SetText("text-input", "abc");
        f.Click("text-run");
        Assert.Contains("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", f.ResultText("text-result"));

        f.Open("passwordcheck");
        f.SetText("gen-length", "24");
        f.Click("gen-run");
        var pw = f.ResultText("gen-result");
        Assert.Equal(24, pw.Length);
    }

    [Fact]
    public void T23_HeaderAnalyzerFlagsSpoofedSample()
    {
        f.Open("headeranalyzer");
        f.RunSample(20);
        var page = f.Find("page-headeranalyzer")!;
        Assert.True(page.FindAllDescendants(f.Cf.ByControlType(ControlType.DataGrid)).Length >= 2);
    }

    [Fact]
    public void T24_RealWifiScanFailsGracefully()
    {
        // CI runners have no Wi-Fi adapter: the scan must show a message, not crash.
        f.Open("wificheck");
        f.Click("run");
        Thread.Sleep(6000);
        Assert.True(f.Alive);
        Assert.DoesNotContain("unhandled", ReadLog());
    }

    [Fact]
    public void T30_ArabicInterface()
    {
        f.Open("subnet");
        f.Click("lang");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ToolTitle == "حاسبة الشبكات الفرعية", TimeSpan.FromSeconds(10));
        Assert.Equal("حاسبة الشبكات الفرعية", f.ToolTitle);
        foreach (var id in new[] { "subnet", "healthcheck", "passwordcheck", "portcheck", "headeranalyzer", "lockouttracer", "hashchecker", "jwt", "wifiqr", "reputation", "spf-record-analyzer", "dmarc-record-analyzer", "dkim-record-checker", "dnslookup", "ipconflict", "tlscheck", "syslogserver", "eventid", "home" })
        {
            f.Open(id);
            if (id != "home") Assert.Equal("done", f.RunSample(120));
            f.Capture(id + "-ar");
        }
        f.Click("lang");
        FlaUI.Core.Tools.Retry.WhileFalse(() => f.ToolTitle == "All tools", TimeSpan.FromSeconds(10));
        Assert.Equal("All tools", f.ToolTitle);
    }

    [Fact]
    public void T99_NoUnhandledErrorsAndStillRunning()
    {
        Assert.True(f.Alive);
        var log = ReadLog();
        Assert.DoesNotContain("unhandled", log);
        Assert.DoesNotContain("unobserved", log);
    }

    static string ReadLog()
    {
        var p = Path.Combine(Path.GetTempPath(), "NetSecAtlasTools.log");
        return File.Exists(p) ? File.ReadAllText(p) : "";
    }
}
