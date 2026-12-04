using System.Windows;
using System.Windows.Controls;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools.Pages;

/// <summary>TLS Checker: why a site or service shows a TLS error, with the fix. Handshakes only.</summary>
public sealed class TlsCheckerPage : ToolPage
{
    string _target = "", _output = "";
    TlsReport? _report;

    public TlsCheckerPage() : base("tlscheck", "TLS Checker", "فاحص TLS",
        "Find the cause of a TLS or SSL error: certificate name, expiry and chain, missing intermediates, and which TLS versions the server accepts.",
        "اعرف سبب خطأ TLS أو SSL: اسم الشهادة وانتهاؤها وسلسلتها والشهادة الوسيطة الناقصة، وإصدارات TLS التي يقبلها الخادم.", "tls-checker") { }

    protected override async Task OnDemoAsync()
    {
        _target = "example.com";
        await RunAsync();
    }

    protected override UIElement BuildBody()
    {
        var target = U.Input(_target, mono: true).Aid("input"); target.Width = 360;
        target.TextChanged += (_, _) => _target = target.Text;
        target.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) _ = RunAsync(); };
        var s = U.Stack(U.Card(U.Stack(
            U.P(Tr.T("Type a host name, host:port or URL (for example mail.example.com:465). The tool makes TLS handshakes from this PC and reads the certificate; it sends no data and uses no web service.",
                     "اكتب اسم الخادم أو اسم:منفذ أو رابطًا (مثل mail.example.com:465). الأداة تجري مصافحات TLS من هذا الجهاز وتقرأ الشهادة؛ لا ترسل بيانات ولا تستخدم خدمة ويب."), U.Muted),
            U.Row(target, U.AsyncBtn(Tr.T("Check", "افحص"), RunAsync, true).Aid("run"), U.Btn(Tr.T("Copy result", "نسخ النتيجة"), () => U.Copy(_output)).Aid("copy")))));
        if (_report is { } r)
        {
            var findings = U.Stack(U.Row(U.Badge(r.Overall, r.Overall switch { Level.Ok => Tr.T("No problems found", "لا توجد مشكلات"), Level.Warn => Tr.T("Works, with warnings", "يعمل مع تحذيرات"), _ => Tr.T("TLS problem", "مشكلة TLS") }),
                new TextBlock { Text = r.Connected ? $"{r.Protocol} · {r.Cipher}{(r.Alpn.Length > 0 ? " · ALPN " + r.Alpn : "")} · {r.HandshakeMs} ms" : r.Error, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap }));
            foreach (var f in r.Findings) findings.Children.Add(U.FindingRow(f.Level, f.Title, f.Detail));
            s.Children.Add(U.Card(findings));
            if (r.Protocols.Count > 0)
                s.Children.Add(U.Card(U.Stack(U.H(Tr.T("TLS versions", "إصدارات TLS")),
                    U.Table(new[] { Tr.T("Version", "الإصدار"), Tr.T("Accepted", "مقبول"), Tr.T("Cipher / reason", "التشفير / السبب") },
                        r.Protocols.Select(p => new[] { p.Name, p.Supported ? "✔" : "✘", p.Detail })),
                    U.P(Tr.T("\"✘\" can also mean that Windows on this PC has that version turned off (TLS 1.0/1.1 are off on recent Windows 11; Windows 10 has no TLS 1.3 client).",
                             "«✘» قد تعني أيضًا أن ويندوز على هذا الجهاز أوقف هذا الإصدار (TLS 1.0 و1.1 متوقفان في إصدارات ويندوز 11 الحديثة، وويندوز 10 لا يدعم TLS 1.3 كعميل)."), U.Muted))));
            if (r.Chain.Count > 0)
                s.Children.Add(U.Card(U.Stack(U.H(Tr.T($"Certificate chain (the server sent {r.CertsSentByServer})", $"سلسلة الشهادات (أرسل الخادم {r.CertsSentByServer})")),
                    U.Table(new[] { "#", Tr.T("Subject", "الموضوع"), Tr.T("Issuer", "المُصدر"), Tr.T("Expires (UTC)", "ينتهي (UTC)"), Tr.T("Key", "المفتاح"), Tr.T("Signature", "التوقيع"), Tr.T("Status", "الحالة") },
                        r.Chain.Select((c, i) => new[] { i.ToString(), c.Subject, c.Issuer, c.NotAfterUtc.ToString("yyyy-MM-dd"), c.Key, c.Signature, c.Status })),
                    r.Sans.Count > 0 ? U.P(Tr.T("Names in the certificate: ", "الأسماء في الشهادة: ") + string.Join(", ", r.Sans.Take(30)), U.Muted) : new TextBlock())));
            s.Children.Add(U.Row(U.Link(Tr.T("Fixing certificate errors", "إصلاح أخطاء الشهادات"), Links.Article("tls-certificate-errors-troubleshooting"))));
        }
        s.Children.Add(U.Card(U.Stack(U.H(Tr.T("Result", "النتيجة")), U.Output(_output, 220))));
        return U.Scroll(s);
    }

    async Task RunAsync()
    {
        var t = TlsCheck.ParseTarget(_target);
        if (t is null)
        {
            _output = Tr.T("Enter a host name, host:port or URL.", "أدخل اسم خادم أو اسم:منفذ أو رابطًا."); _report = null;
            SetStatus(_output); Rebuild(); return;
        }
        SetStatus(Tr.T($"Checking {t.Value.Host}:{t.Value.Port}…", $"جارٍ فحص {t.Value.Host}:{t.Value.Port}…"));
        _report = await TlsCheck.CheckAsync(t.Value.Host, t.Value.Port, TimeSpan.FromSeconds(10));
        _output = TlsCheck.ToText(_report);
        SetStatus(Tr.T($"Checked {t.Value.Host}:{t.Value.Port} at {DateTime.Now:HH:mm:ss}.", $"تم فحص {t.Value.Host}:{t.Value.Port} الساعة {DateTime.Now:HH:mm:ss}."));
        Rebuild();
    }
}
