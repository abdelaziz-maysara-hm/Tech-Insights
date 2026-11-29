using System.Text;

namespace NetSecAtlas.Core;

public sealed record DmarcTag(string Name, string Value, string Explanation);

public sealed record DmarcResult(
    bool Ok,
    string? Error,
    string? Record,
    IReadOnlyList<string> OtherTxt,
    IReadOnlyList<DmarcTag> Tags,
    string? Policy,
    string Text);

/// <summary>Parse and explain a DMARC TXT record (RFC 7489, with RFC 9989 notes). No extra DNS beyond the record you already have.</summary>
public static class DmarcRecord
{
    public const string Sample = "v=DMARC1; p=reject; rua=mailto:dmarc@example.com; adkim=s; aspf=s";

    public static DmarcResult Parse(string raw, string? domain = null)
    {
        var record = (raw ?? "").Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(record))
            return Fail(Tr.T("Paste a DMARC record, or look up a domain first.", "الصق سجل DMARC، أو ابحث عن نطاق أولًا."));

        if (!record.StartsWith("v=DMARC1", StringComparison.OrdinalIgnoreCase))
            return Fail(Tr.T("This is not a DMARC record (it should start with v=DMARC1).", "هذا ليس سجل DMARC (يجب أن يبدأ بـ v=DMARC1)."), record);

        var tags = new List<DmarcTag>();
        string? policy = null;
        foreach (var part in record.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var eq = part.IndexOf('=');
            if (eq <= 0) continue;
            var name = part[..eq].Trim().ToLowerInvariant();
            var value = part[(eq + 1)..].Trim();
            if (name == "p") policy = value.ToLowerInvariant();
            tags.Add(new(name, value, Explain(name, value)));
        }

        if (tags.All(t => t.Name != "p"))
            return Fail(Tr.T("A DMARC record must include a p= policy.", "سجل DMARC يجب أن يتضمن سياسة p=."), record);

        var sb = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(domain))
            sb.AppendLine(Tr.T($"DMARC record for {domain} (looked up at _dmarc.{domain})", $"سجل DMARC للنطاق {domain} (من _dmarc.{domain})"));
        sb.AppendLine(record);
        sb.AppendLine();
        foreach (var t in tags)
        {
            sb.AppendLine($"• {t.Name}={t.Value}");
            sb.AppendLine("  " + t.Explanation);
        }
        return new(true, null, record, Array.Empty<string>(), tags, policy, sb.ToString().TrimEnd());
    }

    public static DmarcResult FromTxtRecords(IEnumerable<string> txt, string? domain = null)
    {
        var all = (txt ?? Array.Empty<string>()).Select(s => s.Trim()).Where(s => s.Length > 0).ToList();
        var dmarc = all.Where(s => s.StartsWith("v=DMARC1", StringComparison.OrdinalIgnoreCase)).ToList();
        var other = all.Except(dmarc).ToList();
        if (dmarc.Count == 0)
        {
            var msg = Tr.T(
                "No DMARC record (no TXT starting with v=DMARC1 at _dmarc.<domain>). Receivers have no DMARC policy for this name.",
                "لا يوجد سجل DMARC (لا TXT يبدأ بـ v=DMARC1 عند _dmarc.<نطاق>). لا سياسة DMARC لدى المستقبلين لهذا الاسم.");
            return new(false, msg, null, other, Array.Empty<DmarcTag>(), null, msg);
        }
        if (dmarc.Count > 1)
        {
            var msg = Tr.T(
                "More than one DMARC record was published at this name. Keep a single v=DMARC1 record.",
                "نُشر أكثر من سجل DMARC عند هذا الاسم. أبقِ سجل v=DMARC1 واحدًا فقط.");
            return new(false, msg, string.Join("\n", dmarc), other, Array.Empty<DmarcTag>(), null, msg);
        }
        var parsed = Parse(dmarc[0], domain);
        return parsed with { OtherTxt = other };
    }

    static DmarcResult Fail(string error, string? record = null) =>
        new(false, error, record, Array.Empty<string>(), Array.Empty<DmarcTag>(), null, error);

    static string Explain(string name, string value)
    {
        var v = value.ToLowerInvariant();
        return name switch
        {
            "v" => Tr.T("Record version. v=DMARC1 is the only version in use.", "إصدار السجل. v=DMARC1 هو الإصدار المستخدم."),
            "p" => v switch
            {
                "none" => Tr.T("Policy none: do not change how the message is delivered; typically used while collecting reports.",
                               "سياسة none: لا تغيّر تسليم الرسالة؛ تُستخدم عادة أثناء جمع التقارير."),
                "quarantine" => Tr.T("Policy quarantine: treat failing messages as suspicious (often the spam folder).",
                                     "سياسة quarantine: تعامل الرسائل المخالفة كمشبوهة (غالبًا مجلد الرسائل غير المرغوب فيها)."),
                "reject" => Tr.T("Policy reject: refuse messages that fail DMARC.",
                                 "سياسة reject: ارفض الرسائل التي تفشل في DMARC."),
                _ => Tr.T($"Unrecognized policy '{value}'. Expected none, quarantine or reject.",
                          $"سياسة غير معروفة '{value}'. المتوقع none أو quarantine أو reject."),
            },
            "sp" => Tr.T(
                $"Policy for subdomains of this domain: {value}. If sp is absent, p applies to subdomains as well.",
                $"سياسة النطاقات الفرعية: {value}. إذا غاب sp، تنطبق p على النطاقات الفرعية أيضًا."),
            "rua" => Tr.T(
                $"Aggregate report addresses: {value}. These are periodic XML summaries, not a live block list.",
                $"عناوين التقارير المجمّعة: {value}. هذه ملخصات XML دورية، وليست قائمة حظر مباشرة."),
            "ruf" => Tr.T(
                $"Failure (forensic) report addresses: {value}. Not every receiver sends these, and they may contain message samples.",
                $"عناوين تقارير الإخفاق: {value}. ليس كل مستقبل يرسلها، وقد تحتوي على عيّنات من الرسائل."),
            "adkim" => Align("DKIM", v),
            "aspf" => Align("SPF", v),
            "fo" => Tr.T(
                $"Failure reporting options: {value}. Receivers that send ruf reports use this to decide when.",
                $"خيارات تقارير الإخفاق: {value}. المستقبلون الذين يرسلون تقارير ruf يستخدمون هذا لتحديد متى يرسلونها."),
            "pct" => Tr.T(
                $"pct={value} asked receivers to apply the policy to that percentage of messages. RFC 9989 says pct must not be used to ramp policy; move from p=none to quarantine or reject on the policy tag itself.",
                $"pct={value} طلب من المستقبلين تطبيق السياسة على هذه النسبة من الرسائل. RFC 9989 يقول إن pct يجب ألا يُستخدم للتدرّج في السياسة؛ انتقل من p=none إلى quarantine أو reject عبر وسم السياسة نفسه."),
            "ri" => Tr.T($"Requested interval between aggregate reports, in seconds: {value} (86400 is one day).",
                         $"الفترة المطلوبة بين التقارير المجمّعة بالثواني: {value} (86400 تعني يومًا)."),
            "rf" => Tr.T($"Forensic report format: {value}.", $"صيغة تقارير الإخفاق: {value}."),
            "np" => Tr.T($"Policy for non-existent subdomains: {value}.", $"سياسة النطاقات الفرعية غير الموجودة: {value}."),
            _ => Tr.T($"Tag '{name}' is passed through as published. This tool does not invent a meaning for unknown tags.",
                      $"الوسم '{name}' يُعرض كما نُشر. هذه الأداة لا تخترع معنى للوسوم غير المعروفة."),
        };
    }

    static string Align(string which, string v) => v switch
    {
        "s" => Tr.T($"Strict {which} alignment: the authenticated identifier must be an exact domain match.",
                    $"محاذاة {which} صارمة: المعرّف المصادق عليه يجب أن يطابق النطاق تمامًا."),
        "r" => Tr.T($"Relaxed {which} alignment (the default): a subdomain of the From domain may still align.",
                    $"محاذاة {which} مرنة (الافتراضي): نطاق فرعي من نطاق From قد يبقى متوافقًا."),
        _ => Tr.T($"{which} alignment value '{v}' is not r or s.", $"قيمة محاذاة {which} '{v}' ليست r أو s."),
    };
}
