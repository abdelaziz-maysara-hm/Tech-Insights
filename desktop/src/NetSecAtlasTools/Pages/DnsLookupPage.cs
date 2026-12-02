using System.Net;
using System.Windows;
using System.Windows.Controls;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools.Pages;

/// <summary>nslookup / dig style record lookup with a resolver picker.</summary>
public sealed class DnsLookupPage : ToolPage
{
    string _name = "example.com", _custom = "", _output = "";
    int _type, _server = 1; // 0 = all common types; server 0 = this PC's DNS, 1.. = public, last = custom
    List<DnsLookupResult> _results = new();

    public DnsLookupPage() : base("dnslookup", "DNS Lookup", "استعلام DNS",
        "Look up A, AAAA, CNAME, MX, NS, TXT, SOA, CAA, SRV and PTR records from your DNS or a public resolver, like nslookup or dig.",
        "اعرض سجلات A وAAAA وCNAME وMX وNS وTXT وSOA وCAA وSRV وPTR من DNS جهازك أو من محلّل عام، مثل nslookup وdig.", "dns-lookup") { }

    static string[] TypeOptions => new[] { Tr.T("All common types", "كل الأنواع الشائعة") }.Concat(DnsLookup.Types).ToArray();
    static string[] ServerOptions => new[] { Tr.T("This PC's DNS server", "خادم DNS في جهازك") }
        .Concat(DnsLookup.PublicResolvers.Select(r => $"{r.Name} ({r.Address})"))
        .Append(Tr.T("Custom server…", "خادم آخر…")).ToArray();

    protected override async Task OnDemoAsync()
    {
        _name = "example.com"; _type = 0; _server = 1;
        await LookupAsync();
    }

    protected override UIElement BuildBody()
    {
        var name = U.Input(_name, mono: true).Aid("input"); name.Width = 320;
        name.TextChanged += (_, _) => _name = name.Text;
        name.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) _ = LookupAsync(); };
        var type = new ComboBox { Width = 170, Margin = new Thickness(0, 0, 8, 8), ItemsSource = TypeOptions, SelectedIndex = _type }.Aid("type");
        type.SelectionChanged += (_, _) => _type = Math.Max(0, type.SelectedIndex);
        var server = new ComboBox { Width = 250, Margin = new Thickness(0, 0, 8, 8), ItemsSource = ServerOptions, SelectedIndex = _server }.Aid("server");
        var custom = U.Input(_custom, mono: true).Aid("custom-server"); custom.Width = 160;
        custom.Visibility = _server == ServerOptions.Length - 1 ? Visibility.Visible : Visibility.Collapsed;
        custom.TextChanged += (_, _) => _custom = custom.Text;
        server.SelectionChanged += (_, _) => { _server = Math.Max(0, server.SelectedIndex); custom.Visibility = _server == ServerOptions.Length - 1 ? Visibility.Visible : Visibility.Collapsed; };

        var rows = _results.SelectMany(r => r.Records.Where(x => x.Section == "answer").Select(x => new[] { x.Type, x.Name, x.Ttl.ToString(), x.Value })).ToList();
        var summary = _results.Select(r => new[] { r.Type, r.Error != null ? Tr.T("no answer", "لا رد") : r.RcodeName, r.Records.Count(x => x.Section == "answer").ToString(), r.Error != null ? "" : $"{r.Milliseconds} ms{(r.ViaTcp ? " TCP" : "")}" }).ToList();

        return U.Scroll(U.Stack(
            U.Card(U.Stack(
                U.P(Tr.T("Type a domain (or an IP address for PTR). The query goes straight to the DNS server you choose over port 53; no web service and no API key. Internal names only resolve on this PC's own DNS server.",
                         "اكتب نطاقًا (أو عنوان IP لسجل PTR). الاستعلام يذهب مباشرة إلى خادم DNS الذي تختاره عبر المنفذ 53؛ بدون خدمة ويب وبدون مفتاح API. الأسماء الداخلية تُحل فقط من خادم DNS الخاص بجهازك."), U.Muted),
                U.Row(name, type),
                U.Row(server, custom),
                U.Row(U.AsyncBtn(Tr.T("Look up", "ابحث"), LookupAsync, true).Aid("run"),
                      U.Btn(Tr.T("Copy result", "نسخ النتيجة"), () => U.Copy(_output)).Aid("copy")))),
            _results.Count == 0 ? new TextBlock() : U.Card(U.Stack(U.H(Tr.T("Records", "السجلات")),
                rows.Count > 0 ? U.Table(new[] { Tr.T("Type", "النوع"), Tr.T("Name", "الاسم"), "TTL", Tr.T("Value", "القيمة") }, rows) : U.P(Tr.T("No records in the answer.", "لا توجد سجلات في الإجابة."), U.Muted),
                U.Table(new[] { Tr.T("Query", "الاستعلام"), Tr.T("Status", "الحالة"), Tr.T("Records", "السجلات"), Tr.T("Time", "الزمن") }, summary))),
            U.Card(U.Stack(U.H(Tr.T("Result", "النتيجة")), U.Output(_output, 260)))));
    }

    IPAddress? PickServer(out string error)
    {
        error = "";
        if (_server == 0)
        {
            var s = DnsLookup.SystemResolvers().FirstOrDefault();
            if (s == null) error = Tr.T("This PC has no DNS server configured. Pick a public resolver.", "لا يوجد خادم DNS مضبوط على هذا الجهاز. اختر محلّلًا عامًا.");
            return s;
        }
        if (_server <= DnsLookup.PublicResolvers.Length) return IPAddress.Parse(DnsLookup.PublicResolvers[_server - 1].Address);
        if (IPAddress.TryParse(_custom.Trim(), out var ip)) return ip;
        error = Tr.T("Enter the custom DNS server as an IP address, for example 192.168.1.1.", "أدخل الخادم الآخر كعنوان IP، مثل 192.168.1.1.");
        return null;
    }

    async Task LookupAsync()
    {
        var server = PickServer(out var err);
        if (server == null || string.IsNullOrWhiteSpace(_name))
        {
            _output = server == null ? err : Tr.T("Enter a domain name or an IP address.", "أدخل اسم نطاق أو عنوان IP.");
            _results.Clear(); SetStatus(_output); Rebuild(); return;
        }
        var types = _type == 0
            ? (DnsLookup.ReverseName(_name) != null ? new[] { "PTR" } : DnsLookup.CommonTypes)
            : new[] { DnsLookup.Types[_type - 1] };
        SetStatus(Tr.T($"Asking {server}…", $"جارٍ سؤال {server}…"));
        var results = new List<DnsLookupResult>();
        foreach (var t in types) results.Add(await DnsLookup.QueryAsync(_name, t, server));
        _results = results;
        _output = DnsLookup.ToText(results);
        var failed = results.Count(r => r.Error != null);
        SetStatus(failed == results.Count
            ? (results[0].Error ?? "")
            : Tr.T($"Done: {results.Sum(r => r.Records.Count(x => x.Section == "answer"))} records from {server}.", $"تم: {results.Sum(r => r.Records.Count(x => x.Section == "answer"))} سجل من {server}."));
        Rebuild();
    }
}
