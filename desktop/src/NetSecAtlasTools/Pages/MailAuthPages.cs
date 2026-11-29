using System.Windows;
using System.Windows.Controls;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools.Pages;

public abstract class MailAuthPage : ToolPage
{
    string _domain = "", _record = "", _output = "";

    protected MailAuthPage(string id, string titleEn, string titleAr, string tagEn, string tagAr, string slug)
        : base(id, titleEn, titleAr, tagEn, tagAr, slug) { }

    protected abstract string SampleRecord { get; }
    protected abstract string SampleDomain { get; }
    protected abstract string QueryName(string domain);
    protected abstract string Analyze(string record, string? domain);
    protected abstract string FromTxt(IReadOnlyList<string> txt, string? domain);

    protected override Task OnDemoAsync()
    {
        _domain = SampleDomain;
        _record = SampleRecord;
        _output = Analyze(_record, _domain);
        SetStatus(Tr.T("Showing a built-in sample (no DNS query).", "عرض عيّنة مدمجة (بدون استعلام DNS)."));
        Rebuild();
        return Task.CompletedTask;
    }

    protected override UIElement BuildBody()
    {
        var domainBox = U.Input(_domain, mono: true).Aid("domain"); domainBox.Width = 320;
        domainBox.TextChanged += (_, _) => _domain = domainBox.Text;
        var recBox = U.Input(_record, multiline: true, height: 90, mono: true).Aid("input");
        recBox.TextChanged += (_, _) => _record = recBox.Text;
        return U.Scroll(U.Stack(
            U.Card(U.Stack(
                U.P(Tr.T(
                    "Look up TXT for the name you type, or paste a record and analyze it on this PC. Besides that lookup, the tool works offline. No API key is used, and include/redirect domains are not queried automatically.",
                    "ابحث عن TXT للاسم الذي تكتبه، أو الصق سجلًا وحلّله على جهازك. ما عدا ذلك الاستعلام، الأداة تعمل دون اتصال. لا يُستخدم مفتاح API، ولا يُستعلم تلقائيًا عن نطاقات include أو redirect."), U.Muted),
                U.Row(domainBox, U.AsyncBtn(Tr.T("Look up TXT", "ابحث في TXT"), LookupAsync, true).Aid("lookup")),
                recBox,
                U.Row(U.Btn(Tr.T("Analyze record", "حلّل السجل"), RunAnalyze, true).Aid("run"),
                      U.Btn(Tr.T("Copy result", "نسخ النتيجة"), () => U.Copy(_output)).Aid("copy")))),
            U.Card(U.Stack(U.H(Tr.T("Result", "النتيجة")), U.Output(_output, 280)))));
    }

    void RunAnalyze()
    {
        _output = Analyze(_record, string.IsNullOrWhiteSpace(_domain) ? null : DnsTxt.NormalizeName(_domain));
        SetStatus(Tr.T("Analyzed on this PC.", "تم التحليل على هذا الجهاز."));
        Rebuild();
    }

    async Task LookupAsync()
    {
        var domain = DnsTxt.NormalizeName(_domain);
        if (string.IsNullOrEmpty(domain))
        {
            _output = Tr.T("Enter a domain name first.", "أدخل اسم نطاق أولًا.");
            SetStatus(_output);
            Rebuild();
            return;
        }
        try
        {
            var qname = QueryName(domain);
            SetStatus(Tr.T($"Querying TXT for {qname}…", $"جارٍ البحث عن TXT لـ {qname}…"));
            var r = await DnsTxt.LookupAsync(qname);
            if (!r.Ok)
            {
                _output = r.Error ?? Tr.T("Lookup failed.", "فشل البحث.");
                SetStatus(_output);
            }
            else
            {
                var body = FromTxt(r.Records, domain);
                var via = Tr.T($"DNS server used: {r.Server}. Records found: {r.Records.Count}.",
                               $"خادم DNS المستخدم: {r.Server}. السجلات الموجودة: {r.Records.Count}.");
                _record = r.Records.Count == 1 ? r.Records[0] : _record;
                _output = body + Environment.NewLine + Environment.NewLine + via;
                SetStatus(Tr.T("Lookup finished.", "انتهى البحث."));
            }
        }
        catch (Exception ex)
        {
            _output = "⚠ " + ex.GetBaseException().Message;
            SetStatus(ex.GetBaseException().Message);
        }
        Rebuild();
    }
}

public sealed class SpfAnalyzerPage : MailAuthPage
{
    public SpfAnalyzerPage() : base("spf-record-analyzer", "SPF Record Analyzer", "محلل سجل SPF",
        "Look up a domain's SPF TXT record, or paste one, and explain each mechanism in Arabic or English.",
        "ابحث عن سجل SPF لنطاق، أو الصق سجلًا، واشرح كل آلية بالعربية أو الإنجليزية.",
        "spf-record-analyzer") { }

    protected override string SampleRecord => SpfRecord.Sample;
    protected override string SampleDomain => "example.com";
    protected override string QueryName(string domain) => domain;
    protected override string Analyze(string record, string? domain) => SpfRecord.Parse(record, domain).Text;
    protected override string FromTxt(IReadOnlyList<string> txt, string? domain) => SpfRecord.FromTxtRecords(txt, domain).Text;
}

public sealed class DmarcAnalyzerPage : MailAuthPage
{
    public DmarcAnalyzerPage() : base("dmarc-record-analyzer", "DMARC Record Analyzer", "محلل سجل DMARC",
        "Look up _dmarc.<domain>, or paste a DMARC record, and explain each tag in Arabic or English.",
        "ابحث عند _dmarc.<نطاق>، أو الصق سجل DMARC، واشرح كل وسم بالعربية أو الإنجليزية.",
        "dmarc-record-analyzer") { }

    protected override string SampleRecord => DmarcRecord.Sample;
    protected override string SampleDomain => "example.com";
    protected override string QueryName(string domain) => "_dmarc." + domain;
    protected override string Analyze(string record, string? domain) => DmarcRecord.Parse(record, domain).Text;
    protected override string FromTxt(IReadOnlyList<string> txt, string? domain) => DmarcRecord.FromTxtRecords(txt, domain).Text;
}
