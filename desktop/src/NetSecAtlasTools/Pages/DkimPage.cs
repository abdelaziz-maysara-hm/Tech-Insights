using System.Windows;
using System.Windows.Controls;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools.Pages;

/// <summary>DKIM record checker: completes the SPF and DMARC analyzers.</summary>
public sealed class DkimPage : ToolPage
{
    string _domain = "", _selector = "", _record = "", _output = "";

    public DkimPage() : base("dkim-record-checker", "DKIM Record Checker", "فاحص سجل DKIM",
        "Look up a DKIM selector, or paste a record, and check the key type, key length and tags. Can try common selectors for you.",
        "ابحث عن محدِّد DKIM أو الصق سجلًا، وافحص نوع المفتاح وطوله والوسوم. يمكنه تجربة المحدِّدات الشائعة بدلًا منك.", "dkim-record-checker") { }

    protected override Task OnDemoAsync()
    {
        _domain = "example.com"; _selector = "s1"; _record = DkimRecord.Sample;
        _output = DkimRecord.Parse(_record, DkimRecord.QueryName(_selector, _domain)).Text;
        SetStatus(Tr.T("Showing a built-in sample (no DNS query).", "عرض عيّنة مدمجة (بدون استعلام DNS)."));
        Rebuild();
        return Task.CompletedTask;
    }

    protected override UIElement BuildBody()
    {
        var domain = U.Input(_domain, mono: true).Aid("domain"); domain.Width = 260;
        domain.TextChanged += (_, _) => _domain = domain.Text;
        var selector = U.Input(_selector, mono: true).Aid("selector"); selector.Width = 160;
        selector.TextChanged += (_, _) => _selector = selector.Text;
        var rec = U.Input(_record, multiline: true, height: 90, mono: true).Aid("input");
        rec.TextWrapping = TextWrapping.Wrap;
        rec.TextChanged += (_, _) => _record = rec.Text;
        return U.Scroll(U.Stack(
            U.Card(U.Stack(
                U.P(Tr.T("The selector is the s= value in a message's DKIM-Signature header (you can paste that header below). The lookup asks your DNS for TXT at selector._domainkey.domain; the key is checked on this PC. No API key.",
                         "المحدِّد هو قيمة s= في ترويسة DKIM-Signature للرسالة (يمكنك لصق الترويسة بالأسفل). البحث يطلب TXT من DNS لديك عند selector._domainkey.domain، ويُفحص المفتاح على جهازك. بدون مفتاح API."), U.Muted),
                U.Row(new TextBlock { Text = Tr.T("Domain", "النطاق"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 8) }, domain,
                      new TextBlock { Text = Tr.T("Selector", "المحدِّد"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 8) }, selector),
                U.Row(U.AsyncBtn(Tr.T("Look up selector", "ابحث عن المحدِّد"), LookupAsync, true).Aid("lookup"),
                      U.AsyncBtn(Tr.T("Try common selectors", "جرّب المحدِّدات الشائعة"), ScanAsync).Aid("scan")),
                U.P(Tr.T("Or paste a DKIM record or a DKIM-Signature header:", "أو الصق سجل DKIM أو ترويسة DKIM-Signature:")),
                rec,
                U.Row(U.Btn(Tr.T("Check record", "افحص السجل"), RunCheck).Aid("run"),
                      U.Btn(Tr.T("Copy result", "نسخ النتيجة"), () => U.Copy(_output)).Aid("copy")))),
            U.Card(U.Stack(U.H(Tr.T("Result", "النتيجة")), U.Output(_output, 300)))));
    }

    void RunCheck()
    {
        var (s, d) = DkimRecord.FromSignatureHeader(_record);
        if (s != null && d != null)
        {
            _selector = s; _domain = d;
            _output = Tr.T($"Found selector {s} and domain {d} in the header. Press \"Look up selector\" to fetch the key.",
                           $"وُجد المحدِّد {s} والنطاق {d} في الترويسة. اضغط «ابحث عن المحدِّد» لجلب المفتاح.");
        }
        else _output = DkimRecord.Parse(_record).Text;
        SetStatus(Tr.T("Checked on this PC.", "تم الفحص على هذا الجهاز."));
        Rebuild();
    }

    async Task LookupAsync()
    {
        if (string.IsNullOrWhiteSpace(_domain) || string.IsNullOrWhiteSpace(_selector))
        {
            _output = Tr.T("Enter both the domain and the selector, or use \"Try common selectors\".", "أدخل النطاق والمحدِّد معًا، أو استخدم «جرّب المحدِّدات الشائعة».");
            SetStatus(_output); Rebuild(); return;
        }
        var qname = DkimRecord.QueryName(_selector, _domain);
        SetStatus(Tr.T($"Querying TXT for {qname}…", $"جارٍ البحث عن TXT لـ {qname}…"));
        var r = await DnsTxt.LookupAsync(qname);
        if (!r.Ok) _output = "⚠ " + r.Error;
        else if (DkimRecord.PickRecord(r.Records) is { } rec)
        {
            _record = rec;
            _output = DkimRecord.Parse(rec, qname).Text + Environment.NewLine + Environment.NewLine + Tr.T($"DNS server used: {r.Server}.", $"خادم DNS المستخدم: {r.Server}.");
        }
        else _output = Tr.T($"No DKIM key found at {qname}. Check the selector: it is the s= value in the DKIM-Signature header of a message from this domain.",
                            $"لا يوجد مفتاح DKIM عند {qname}. راجع المحدِّد: هو قيمة s= في ترويسة DKIM-Signature لرسالة من هذا النطاق.");
        SetStatus(Tr.T("Lookup finished.", "انتهى البحث."));
        Rebuild();
    }

    async Task ScanAsync()
    {
        var domain = DnsTxt.NormalizeName(_domain);
        if (domain.Length == 0) { _output = Tr.T("Enter a domain first.", "أدخل نطاقًا أولًا."); SetStatus(_output); Rebuild(); return; }
        var found = new List<string>();
        var sb = new System.Text.StringBuilder();
        int i = 0;
        foreach (var sel in DkimRecord.CommonSelectors)
        {
            SetStatus(Tr.T($"Trying {sel} ({++i}/{DkimRecord.CommonSelectors.Length})…", $"تجربة {sel} ({i}/{DkimRecord.CommonSelectors.Length})…"));
            var q = DkimRecord.QueryName(sel, domain);
            var r = await DnsTxt.LookupAsync(q);
            if (r.Ok && DkimRecord.PickRecord(r.Records) is { } rec)
            {
                found.Add(sel);
                var p = DkimRecord.Parse(rec, q);
                sb.AppendLine($"✔ {sel}: {p.KeyType.ToUpperInvariant()}{(p.KeyBits > 0 ? $" {p.KeyBits}" : "")} {(p.Ok ? "" : Tr.T("(has problems, check it below)", "(به مشكلات، افحصه بالأسفل)"))}");
                if (found.Count == 1) { _selector = sel; _record = rec; }
            }
        }
        _output = found.Count == 0
            ? Tr.T($"None of the {DkimRecord.CommonSelectors.Length} common selectors has a key on {domain}. This does not mean the domain has no DKIM: selectors can have any name. Get the s= value from a received message's DKIM-Signature header.",
                   $"لا يوجد مفتاح على {domain} لأي من المحدِّدات الشائعة الـ {DkimRecord.CommonSelectors.Length}. هذا لا يعني أن النطاق بلا DKIM: المحدِّد يمكن أن يحمل أي اسم. خذ قيمة s= من ترويسة DKIM-Signature لرسالة وصلتك.")
            : Tr.T($"Selectors with a key on {domain}:", $"المحدِّدات التي لها مفتاح على {domain}:") + Environment.NewLine + sb +
              Environment.NewLine + DkimRecord.Parse(_record, DkimRecord.QueryName(_selector, domain)).Text;
        SetStatus(Tr.T($"Tried {DkimRecord.CommonSelectors.Length} selectors, found {found.Count}.", $"جُرّب {DkimRecord.CommonSelectors.Length} محدِّدًا، ووُجد {found.Count}."));
        Rebuild();
    }
}
