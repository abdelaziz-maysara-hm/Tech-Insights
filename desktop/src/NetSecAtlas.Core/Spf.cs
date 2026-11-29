using System.Text;
using System.Text.RegularExpressions;

namespace NetSecAtlas.Core;

public sealed record SpfTerm(string Raw, string Qualifier, string Mechanism, string? Argument, bool CountsAsLookup, string Explanation);

public sealed record SpfResult(
    bool Ok,
    string? Error,
    string? Record,
    IReadOnlyList<string> OtherTxt,
    IReadOnlyList<SpfTerm> Terms,
    int DnsLookups,
    bool TooManyLookups,
    string Text);

/// <summary>Parse and explain an SPF TXT record (RFC 7208). Does not follow include/redirect with extra queries.</summary>
public static class SpfRecord
{
    public const string Sample = "v=spf1 include:_spf.google.com ip4:192.0.2.0/24 -all";

    public static SpfResult Parse(string raw, string? domain = null)
    {
        var record = (raw ?? "").Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(record))
            return Fail(Tr.T("Paste an SPF record, or look up a domain first.", "الصق سجل SPF، أو ابحث عن نطاق أولًا."));

        if (!record.StartsWith("v=spf1", StringComparison.OrdinalIgnoreCase))
            return Fail(Tr.T("This is not an SPF record (it should start with v=spf1).", "هذا ليس سجل SPF (يجب أن يبدأ بـ v=spf1)."), record);

        var tokens = Regex.Split(record, @"\s+").Where(t => t.Length > 0).Skip(1).ToList();
        var terms = new List<SpfTerm>();
        foreach (var token in tokens) terms.Add(ParseTerm(token));

        int lookups = terms.Count(t => t.CountsAsLookup);
        bool tooMany = lookups > 10;
        var sb = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(domain))
            sb.AppendLine(Tr.T($"SPF record for {domain}", $"سجل SPF للنطاق {domain}"));
        sb.AppendLine(record);
        sb.AppendLine();
        foreach (var t in terms)
        {
            sb.AppendLine($"• {t.Raw}");
            sb.AppendLine("  " + t.Explanation);
        }
        sb.AppendLine();
        sb.AppendLine(Tr.T(
            $"Mechanisms that would cause a DNS lookup if evaluated: {lookups} (the RFC 7208 limit is 10).",
            $"الآليات التي تتسبب في استعلام DNS عند التقييم: {lookups} (حد RFC 7208 هو 10)."));
        if (tooMany)
            sb.AppendLine(Tr.T(
                "This record already names more than 10 such mechanisms, so receivers may treat it as PermError without evaluating the rest.",
                "هذا السجل يذكر أكثر من 10 آليات من هذا النوع، وقد يعتبره المستقبل PermError دون إكمال التقييم."));
        if (terms.Any(t => t.Mechanism is "include" or "redirect" or "a" or "mx" or "exists" or "ptr"))
            sb.AppendLine(Tr.T(
                "This tool explains the record you asked for. It does not automatically query include or redirect domains.",
                "هذه الأداة تشرح السجل الذي طلبته. لا تستعلم تلقائيًا عن نطاقات include أو redirect."));
        if (terms.Any(t => t.Mechanism == "ptr"))
            sb.AppendLine(Tr.T(
                "The ptr mechanism is slow and is discouraged by RFC 7208.",
                "آلية ptr بطيئة وRFC 7208 لا يشجّع على استخدامها."));

        return new(true, null, record, Array.Empty<string>(), terms, lookups, tooMany, sb.ToString().TrimEnd());
    }

    public static SpfResult FromTxtRecords(IEnumerable<string> txt, string? domain = null)
    {
        var all = (txt ?? Array.Empty<string>()).Select(s => s.Trim()).Where(s => s.Length > 0).ToList();
        var spf = all.Where(s => s.StartsWith("v=spf1", StringComparison.OrdinalIgnoreCase)).ToList();
        var other = all.Except(spf).ToList();
        if (spf.Count == 0)
        {
            var msg = Tr.T(
                "No SPF record (no TXT starting with v=spf1). Mail receivers will not find an SPF policy for this name.",
                "لا يوجد سجل SPF (لا TXT يبدأ بـ v=spf1). مستقبلو البريد لن يجدوا سياسة SPF لهذا الاسم.");
            return new(false, msg, null, other, Array.Empty<SpfTerm>(), 0, false, msg);
        }
        if (spf.Count > 1)
        {
            var msg = Tr.T(
                "More than one SPF record was published. RFC 7208 treats that as PermError; keep a single v=spf1 record.",
                "نُشر أكثر من سجل SPF. RFC 7208 يعتبر ذلك PermError؛ أبقِ سجل v=spf1 واحدًا فقط.");
            return new(false, msg, string.Join("\n", spf), other, Array.Empty<SpfTerm>(), 0, false, msg);
        }
        var parsed = Parse(spf[0], domain);
        return parsed with { OtherTxt = other, Text = string.IsNullOrEmpty(string.Join("", other)) ? parsed.Text : parsed.Text + Environment.NewLine + Environment.NewLine + Tr.T($"Other TXT records: {other.Count}.", $"سجلات TXT أخرى: {other.Count}.") };
    }

    static SpfResult Fail(string error, string? record = null) =>
        new(false, error, record, Array.Empty<string>(), Array.Empty<SpfTerm>(), 0, false, error);

    static SpfTerm ParseTerm(string token)
    {
        var q = '+';
        var rest = token;
        if (token[0] is '+' or '-' or '~' or '?')
        {
            q = token[0];
            rest = token[1..];
        }
        string mech, arg = "";
        var eq = rest.IndexOf('=');
        var colon = rest.IndexOf(':');
        if (eq > 0 && (colon < 0 || eq < colon) && rest[..eq].ToLowerInvariant() is "redirect" or "exp")
        {
            mech = rest[..eq].ToLowerInvariant();
            arg = rest[(eq + 1)..];
        }
        else if (colon > 0)
        {
            mech = rest[..colon].ToLowerInvariant();
            arg = rest[(colon + 1)..];
        }
        else mech = rest.ToLowerInvariant();

        bool lookup = mech is "include" or "a" or "mx" or "ptr" or "exists" or "redirect";
        var explanation = Explain(q, mech, arg);
        return new(token, q.ToString(), mech, string.IsNullOrEmpty(arg) ? null : arg, lookup, explanation);
    }

    static string QualifierLabel(char q) => q switch
    {
        '-' => Tr.T("Fail", "فشل"),
        '~' => Tr.T("SoftFail", "فشل لطيف"),
        '?' => Tr.T("Neutral", "حياد"),
        _ => Tr.T("Pass", "نجاح"),
    };

    static string Explain(char q, string mech, string arg)
    {
        var result = QualifierLabel(q);
        return mech switch
        {
            "all" => Tr.T(
                $"Matches any sender that did not match an earlier term. Result: {result}.",
                $"يطابق أي مرسل لم يطابق حدًا سابقًا. النتيجة: {result}."),
            "include" => string.IsNullOrEmpty(arg)
                ? Tr.T("include is missing a domain.", "آلية include بلا نطاق.")
                : Tr.T(
                    $"If the SPF record at {arg} returns Pass, this term is a {result}. That lookup counts toward the limit of 10.",
                    $"إذا أعاد سجل SPF عند {arg} نتيجة Pass، فهذه الحدّة {result}. هذا الاستعلام يُحتسب ضمن حد الـ 10."),
            "a" => Tr.T(
                string.IsNullOrEmpty(arg)
                    ? $"Matches if the sender's IP is one of this domain's A/AAAA addresses. Result: {result}. Causes a DNS lookup."
                    : $"Matches if the sender's IP is an A/AAAA address of {arg}. Result: {result}. Causes a DNS lookup.",
                string.IsNullOrEmpty(arg)
                    ? $"يطابق إذا كان عنوان المرسل من عناوين A/AAAA لهذا النطاق. النتيجة: {result}. يتسبب في استعلام DNS."
                    : $"يطابق إذا كان عنوان المرسل من عناوين A/AAAA لـ {arg}. النتيجة: {result}. يتسبب في استعلام DNS."),
            "mx" => Tr.T(
                string.IsNullOrEmpty(arg)
                    ? $"Matches if the sender's IP is one of this domain's MX hosts. Result: {result}. Causes a DNS lookup."
                    : $"Matches if the sender's IP is an MX host of {arg}. Result: {result}. Causes a DNS lookup.",
                string.IsNullOrEmpty(arg)
                    ? $"يطابق إذا كان عنوان المرسل من مضيفات MX لهذا النطاق. النتيجة: {result}. يتسبب في استعلام DNS."
                    : $"يطابق إذا كان عنوان المرسل من مضيفات MX لـ {arg}. النتيجة: {result}. يتسبب في استعلام DNS."),
            "ip4" => Tr.T(
                $"Matches the IPv4 address or prefix {arg}. Result: {result}. No DNS lookup.",
                $"يطابق عنوان أو بادئة IPv4 {arg}. النتيجة: {result}. بلا استعلام DNS."),
            "ip6" => Tr.T(
                $"Matches the IPv6 address or prefix {arg}. Result: {result}. No DNS lookup.",
                $"يطابق عنوان أو بادئة IPv6 {arg}. النتيجة: {result}. بلا استعلام DNS."),
            "exists" => Tr.T(
                $"Looks up an A record for {arg}; any answer is a match. Result: {result}. Causes a DNS lookup.",
                $"يبحث عن سجل A لـ {arg}؛ أي جواب يُعد مطابقة. النتيجة: {result}. يتسبب في استعلام DNS."),
            "ptr" => Tr.T(
                $"Uses the client's PTR name (discouraged). Result: {result}. Causes DNS lookups.",
                $"يستخدم اسم PTR للعميل (غير مستحسن). النتيجة: {result}. يتسبب في استعلامات DNS."),
            "redirect" => Tr.T(
                $"If no mechanism matched, use the SPF record at {arg} instead. This counts as a DNS lookup.",
                $"إذا لم تطابق أي آلية، يُستخدم سجل SPF عند {arg} بدلًا منه. يُحتسب هذا استعلام DNS."),
            "exp" => Tr.T(
                $"Explanation domain {arg}: used only when the result is Fail, to build a reason string.",
                $"نطاق الشرح {arg}: يُستخدم فقط عندما تكون النتيجة Fail لبناء نص السبب."),
            _ => Tr.T($"Unrecognized term '{mech}'. Receivers may ignore it or treat the record as PermError.",
                      $"حدّ غير معروف '{mech}'. قد يتجاهله المستقبل أو يعتبر السجل PermError."),
        };
    }
}
