using System.Security.Cryptography;
using System.Text;

namespace NetSecAtlas.Core;

public sealed record DkimTag(string Name, string Value, string Explanation);
public sealed record DkimFinding(Level Level, string Text);

public sealed record DkimResult(
    bool Ok, string? Error, string? Record, string KeyType, int KeyBits,
    IReadOnlyList<DkimTag> Tags, IReadOnlyList<DkimFinding> Findings, string Text);

/// <summary>
/// DKIM public-key record checker (RFC 6376, RFC 8301, RFC 8463). Looks up TXT at selector._domainkey.domain,
/// decodes the key on this PC and reports its type and size. Signatures on messages are not verified here.
/// </summary>
public static class DkimRecord
{
    public const string Sample = "v=DKIM1; k=rsa; p=MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA1/bsqLEZL7nD0lEL+NH0HmRy6FBRt/qPxZUZ8THL2AF4tmxP0GPp9Rp+EyHtiVnqi7TTulj+cuJ4L2qipUV6v9dQYUyaRl2Fxhz3dLeAJhUPb8yYwaAi25nKAs/Xt0b4NgWv2oGL1xaRYrutLmdfsVLlg+6SKYh+/5cxMyrLDJgJFGvCJJ7E3APhygZobKSUPbJcB8aN+OgUE5ZQljKFZK7fZjYwgZuGcxNO3Kt59CcVsFlo/yK3zubgNgUWzvu+ycUP1GMzVOp4yrz+9O9Yn7djxt0SRDcJK/in3L9AT0r2SrjFsC4LcRBqo4gCTOsIiUYO/6tE7y7k70YzI3EXcQIDAQAB";

    /// <summary>
    /// Selectors tried when you do not know yours. These are defaults used by common mail services and software;
    /// a domain can use any selector name, so "not found" here does not mean the domain has no DKIM.
    /// </summary>
    public static readonly string[] CommonSelectors =
    {
        "default", "google", "selector1", "selector2", "k1", "k2", "k3", "s1", "s2", "dkim", "mail", "smtp",
        "mx", "key1", "key2", "sig1", "fm1", "fm2", "fm3", "protonmail", "protonmail2", "protonmail3",
        "zendesk1", "zendesk2", "mandrill", "everlytickey1", "everlytickey2", "mxvault", "pm", "200608",
    };

    public static string QueryName(string selector, string domain) => $"{selector.Trim().Trim('.')}._domainkey.{DnsTxt.NormalizeName(domain)}";

    /// <summary>Gets the s= selector and d= domain from a pasted DKIM-Signature header, if there is one.</summary>
    public static (string? Selector, string? Domain) FromSignatureHeader(string header)
    {
        if (string.IsNullOrWhiteSpace(header) || header.IndexOf("DKIM-Signature", StringComparison.OrdinalIgnoreCase) < 0) return (null, null);
        var flat = System.Text.RegularExpressions.Regex.Replace(header, @"\r?\n[ \t]+", " ");
        var s = System.Text.RegularExpressions.Regex.Match(flat, @"(?:^|[;\s])s=([A-Za-z0-9._-]+)");
        var d = System.Text.RegularExpressions.Regex.Match(flat, @"(?:^|[;\s])d=([A-Za-z0-9._-]+)");
        return (s.Success ? s.Groups[1].Value : null, d.Success ? d.Groups[1].Value : null);
    }

    public static DkimResult Parse(string raw, string? queriedName = null)
    {
        var record = (raw ?? "").Trim().Trim('"').Replace("\" \"", "");
        if (record.Length == 0) return Fail(Tr.T("Paste a DKIM record, or look up a selector first.", "الصق سجل DKIM، أو ابحث عن محدِّد (selector) أولًا."));

        var tags = new List<DkimTag>();
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in record.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var eq = part.IndexOf('=');
            if (eq <= 0) continue;
            var name = part[..eq].Trim().ToLowerInvariant();
            var value = string.Concat(part[(eq + 1)..].Where(c => !char.IsWhiteSpace(c)));
            map[name] = value;
            tags.Add(new(name, value.Length > 60 ? value[..28] + "…" + value[^28..] : value, Explain(name, value)));
        }
        if (!map.ContainsKey("p"))
            return Fail(Tr.T("This is not a DKIM key record: it has no p= tag.", "هذا ليس سجل مفتاح DKIM: لا يحتوي على الوسم p=."), record);
        if (map.TryGetValue("v", out var v) && !v.Equals("DKIM1", StringComparison.Ordinal))
            return Fail(Tr.T("v= must be exactly DKIM1 (or be left out).", "الوسم v= يجب أن يكون DKIM1 تمامًا (أو يُحذف)."), record);

        var findings = new List<DkimFinding>();
        var keyType = map.TryGetValue("k", out var k) ? k.ToLowerInvariant() : "rsa";
        int bits = 0;
        var p = map["p"];
        if (p.Length == 0)
            findings.Add(new(Level.Bad, Tr.T("The key is empty (p=): this selector has been revoked, so mail signed with it fails DKIM.",
                                              "المفتاح فارغ (p=): هذا المحدِّد أُلغي، فالرسائل الموقّعة به تفشل في DKIM.")));
        else
        {
            byte[] der;
            try { der = Convert.FromBase64String(p); }
            catch (FormatException)
            {
                findings.Add(new(Level.Bad, Tr.T("p= is not valid base64, so receivers cannot use this key. Check for a broken copy-paste or a missing part of a split TXT string.",
                                                  "قيمة p= ليست base64 صالحة، فلا يمكن للمستقبِل استخدام المفتاح. راجع النسخ واللصق أو جزءًا ناقصًا من سجل TXT المقسوم.")));
                der = Array.Empty<byte>();
            }
            if (der.Length > 0)
            {
                if (keyType == "ed25519")
                {
                    bits = der.Length == 32 ? 256 : 0;
                    findings.Add(der.Length == 32
                        ? new(Level.Ok, Tr.T("Ed25519 key, 32 bytes (RFC 8463). Many receivers also expect an RSA signature, so Ed25519 is usually published next to an RSA selector.",
                                             "مفتاح Ed25519 بطول 32 بايت (RFC 8463). كثير من المستقبِلين يتوقعون توقيع RSA أيضًا، لذلك يُنشر Ed25519 عادةً بجانب محدِّد RSA."))
                        : new(Level.Bad, Tr.T($"An Ed25519 key must be 32 bytes; this one is {der.Length}.", $"مفتاح Ed25519 يجب أن يكون 32 بايت؛ هذا طوله {der.Length}.")));
                }
                else if (keyType == "rsa")
                {
                    bits = RsaBits(der);
                    if (bits == 0)
                        findings.Add(new(Level.Bad, Tr.T("p= decodes, but it is not a readable RSA public key.", "قيمة p= تُفك، لكنها ليست مفتاح RSA عامًا مقروءًا.")));
                    else if (bits < 1024)
                        findings.Add(new(Level.Bad, Tr.T($"RSA {bits}-bit: receivers must not accept keys under 1024 bits (RFC 8301). Publish a 2048-bit key.",
                                                         $"RSA بطول {bits} بت: المستقبِلون يجب ألا يقبلوا مفاتيح أقل من 1024 بت (RFC 8301). انشر مفتاحًا بطول 2048 بت.")));
                    else if (bits < 2048)
                        findings.Add(new(Level.Warn, Tr.T($"RSA {bits}-bit: still accepted, but 2048 bits is the usual recommendation today.",
                                                          $"RSA بطول {bits} بت: ما زال مقبولًا، لكن التوصية المعتادة اليوم 2048 بت.")));
                    else
                        findings.Add(new(Level.Ok, Tr.T($"RSA {bits}-bit key.", $"مفتاح RSA بطول {bits} بت.")));
                }
                else findings.Add(new(Level.Bad, Tr.T($"Unknown key type k={keyType}. DKIM defines rsa and ed25519.", $"نوع مفتاح غير معروف k={keyType}. DKIM يعرّف rsa وed25519.")));
            }
        }
        if (map.TryGetValue("t", out var t) && t.Split(':').Any(f => f.Equals("y", StringComparison.OrdinalIgnoreCase)))
            findings.Add(new(Level.Warn, Tr.T("t=y (testing): receivers may treat failures from this key as if the mail were unsigned. Remove it once signing works.",
                                              "t=y (وضع اختبار): قد يعامل المستقبِلون الفشل كأن الرسالة غير موقّعة. احذفه بعد أن يعمل التوقيع.")));
        if (map.TryGetValue("h", out var h) && !h.Split(':').Any(a => a.Equals("sha256", StringComparison.OrdinalIgnoreCase)))
            findings.Add(new(Level.Bad, Tr.T($"h={h} does not allow sha256. SHA-1 must not be used for DKIM any more (RFC 8301).",
                                             $"h={h} لا يسمح بـ sha256. لا يجوز استخدام SHA-1 في DKIM بعد الآن (RFC 8301).")));
        if (map.ContainsKey("g"))
            findings.Add(new(Level.Info, Tr.T("g= was removed from DKIM in RFC 6376 and is ignored by receivers.", "الوسم g= أُزيل من DKIM في RFC 6376 ويتجاهله المستقبِلون.")));

        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(queriedName)) sb.AppendLine(Tr.T($"DKIM record at {queriedName}", $"سجل DKIM في {queriedName}"));
        sb.AppendLine(Tr.T($"Key: {keyType.ToUpperInvariant()}{(bits > 0 ? $", {bits} bits" : "")}", $"المفتاح: {keyType.ToUpperInvariant()}{(bits > 0 ? $"، {bits} بت" : "")}"));
        sb.AppendLine();
        foreach (var f in findings) sb.AppendLine($"[{LevelWord(f.Level)}] {f.Text}");
        sb.AppendLine();
        foreach (var tag in tags) { sb.AppendLine($"• {tag.Name}={tag.Value}"); sb.AppendLine("  " + tag.Explanation); }
        sb.AppendLine();
        sb.AppendLine(Tr.T("This checks the published key only. To test a real message, look at the dkim= result in its Authentication-Results header (Email Header Analyzer).",
                           "هذا يفحص المفتاح المنشور فقط. لاختبار رسالة حقيقية، راجع نتيجة dkim= في ترويسة Authentication-Results (محلل ترويسة البريد)."));
        return new(!findings.Any(f => f.Level == Level.Bad), null, record, keyType, bits, tags, findings, sb.ToString().TrimEnd());
    }

    public static int RsaBits(byte[] der)
    {
        using var rsa = RSA.Create();
        try { rsa.ImportSubjectPublicKeyInfo(der, out _); return rsa.KeySize; } catch (CryptographicException) { }
        try { rsa.ImportRSAPublicKey(der, out _); return rsa.KeySize; } catch (CryptographicException) { }
        return 0;
    }

    /// <summary>Picks the DKIM record out of the TXT strings returned for a selector name.</summary>
    public static string? PickRecord(IEnumerable<string> txt) =>
        txt.Select(s => s.Trim()).FirstOrDefault(s => s.StartsWith("v=DKIM1", StringComparison.OrdinalIgnoreCase))
        ?? txt.Select(s => s.Trim()).FirstOrDefault(s => s.Contains("p=", StringComparison.Ordinal) && (s.Contains("k=", StringComparison.Ordinal) || s.StartsWith("p=", StringComparison.Ordinal)));

    static string LevelWord(Level l) => l switch
    {
        Level.Ok => Tr.T("OK", "سليم"), Level.Warn => Tr.T("Warning", "تحذير"), Level.Bad => Tr.T("Problem", "مشكلة"), _ => Tr.T("Info", "معلومة"),
    };

    static string Explain(string name, string value) => name switch
    {
        "v" => Tr.T("Version. Must be DKIM1.", "الإصدار. يجب أن يكون DKIM1."),
        "k" => Tr.T("Key type: rsa (default) or ed25519.", "نوع المفتاح: rsa (الافتراضي) أو ed25519."),
        "p" => value.Length == 0 ? Tr.T("Public key: empty, so the key is revoked.", "المفتاح العام: فارغ، أي أن المفتاح ملغى.")
                                 : Tr.T("Public key (base64). Receivers use it to check the signature.", "المفتاح العام (base64). يستخدمه المستقبِل للتحقق من التوقيع."),
        "h" => Tr.T("Hash algorithms this key may be used with.", "خوارزميات البصمة المسموح بها مع هذا المفتاح."),
        "t" => Tr.T("Flags: y = testing, s = the d= domain must match exactly (no subdomains).", "أعلام: y = اختبار، s = يجب أن يطابق نطاق d= تمامًا (بدون نطاقات فرعية)."),
        "s" => Tr.T("Service type: * (all, default) or email.", "نوع الخدمة: * (الكل، الافتراضي) أو email."),
        "n" => Tr.T("Notes for people. Ignored by software.", "ملاحظات للبشر. تتجاهلها البرامج."),
        "g" => Tr.T("Granularity (obsolete).", "الدقة (ملغى)."),
        _ => Tr.T("Unknown tag; receivers ignore it.", "وسم غير معروف؛ يتجاهله المستقبِلون."),
    };

    static DkimResult Fail(string error, string? record = null) => new(false, error, record, "", 0, Array.Empty<DkimTag>(), Array.Empty<DkimFinding>(), error);
}
