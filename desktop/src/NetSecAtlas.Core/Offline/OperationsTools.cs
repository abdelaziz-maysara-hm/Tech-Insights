using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace NetSecAtlas.Core;

internal static class OperationsTools
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(200);
    private const int MaxCharacters = 500_000;
    private const int MaxLines = 10_000;
    private static readonly string[] Severities =
        ["Emergency", "Alert", "Critical", "Error", "Warning", "Notice", "Info", "Debug"];

    public static IReadOnlyList<OfflineTool> Items { get; } =
    [
        new("dmarc-report-summary", "DMARC aggregate report", "ملخص تقرير DMARC",
            "Paste a DMARC aggregate XML report, not a ZIP file.", "الصق تقرير DMARC بصيغة XML بعد فك الضغط.",
            "<feedback><policy_published><domain>example.test</domain></policy_published><record><row><source_ip>192.0.2.10</source_ip><count>3</count><policy_evaluated><disposition>none</disposition><dkim>pass</dkim><spf>fail</spf></policy_evaluated></row></record></feedback>",
            "Messages: 3", DmarcReport),
        new("smtp-enhanced-status", "SMTP enhanced status", "حالة SMTP المفصّلة",
            "Enter a single enhanced status code such as 5.1.1.", "أدخل رمز حالة مفصّلًا مثل 5.1.1.",
            "5.1.1", "Bad destination mailbox address", Smtp),
        new("pasted-syslog-summary", "Pasted syslog summary", "ملخص سجل Syslog",
            "Paste raw syslog lines beginning with their <PRI> numbers.", "الصق أسطر Syslog التي تبدأ بالأولوية <PRI>.",
            "<34>Oct 11 22:14:15 router link down\n<13>1 2026-01-01T00:00:00Z host app - - - ready",
            "Critical: 1", Syslog),
        new("iis-w3c-summary", "IIS W3C log summary", "ملخص سجل IIS W3C",
            "Paste W3C logs including the #Fields header and sc-status column.", "الصق سجل W3C مع ترويسة #Fields وعمود sc-status.",
            "#Fields: time cs-method cs-uri-stem sc-status\n12:00:00 GET / 200\n12:00:01 GET /missing 404",
            "404: 1", Iis),
        new("ssh-auth-summary", "SSH authentication log summary", "ملخص سجل مصادقة SSH",
            "Paste authorized sshd log lines. Source addresses are not displayed.", "الصق أسطر sshd المصرّح بها. لا تُعرض عناوين المصدر.",
            "Jan 1 10:00:00 host sshd[123]: Failed password for demo from 192.0.2.1 port 45678 ssh2\nJan 1 10:00:01 host sshd[124]: Accepted publickey for demo from 192.0.2.2 port 45679 ssh2",
            "Accepted: 1", Ssh),
        new("windows-event-xml-summary", "Windows Event XML summary", "ملخص أحداث ويندوز XML",
            "Paste an Event or Events XML export.", "الصق حدثًا أو مجموعة أحداث مُصدّرة بصيغة XML.",
            """<Events xmlns="http://schemas.microsoft.com/win/2004/08/events/event"><Event><System><Provider Name="Example"/><EventID>42</EventID><Level>4</Level></System></Event></Events>""",
            "Example / 42: 1", WindowsEvents),
        new("jsonl-log-summary", "JSON Lines log summary", "ملخص سجل JSON Lines",
            "Paste one JSON object per line. Optional string field: level or severity.", "الصق كائن JSON في كل سطر. حقل المستوى الاختياري: level أو severity.",
            """{"level":"info","message":"ready"}""" + "\n" + """{"level":"error","message":"timeout"}""",
            "error: 1", JsonLines),
        new("key-value-log-inspector", "Key=value log inspector", "فاحص سجل مفتاح وقيمة",
            "Paste key=value logs with double quotes around values containing spaces.", "الصق سجل key=value واستخدم علامات الاقتباس المزدوجة للقيم التي تحتوي على مسافات.",
            "level=info service=worker msg=\"Job ready\"" + "\n" + "level=warning service=worker",
            "msg: 1", KeyValues),
        new("log-severity-tally", "Log severity tally", "إحصاء مستويات خطورة السجل",
            "Enter a severity followed by optional text per line; e.g. WARN disk full.", "أدخل مستوى خطورة يتبعه نص اختياري في كل سطر، مثل WARN disk full.",
            "INFO job started\nWARN disk pressure\nERROR job failed",
            "Warning: 1", Tally),
        new("incident-report-scrubber", "Incident report scrubber", "إخفاء بيانات تقرير الحادث",
            "Paste plain text. Masks likely email and IP addresses only. Review before sharing.", "الصق نصًا عاديًا. تُخفى عناوين البريد وIP المحتملة فقط. راجع الناتج قبل مشاركته.",
            "Contact demo@example.test or connect from 192.0.2.1 and [2001:db8::1]:443.",
            "[EMAIL]", Scrub),
        new("maintenance-window-check", "Maintenance window overlap", "تداخل نوافذ الصيانة",
            "Enter two lines; each has start,end as ISO 8601 timestamps with a UTC offset.", "أدخل سطرين، لكل منهما بداية ونهاية بفاصلة، بصيغة ISO 8601 مع إزاحة التوقيت.",
            "2026-01-01T10:00:00Z,2026-01-01T11:00:00Z\n2026-01-01T10:30:00Z,2026-01-01T11:30:00Z",
            "Overlap: 30 min", Maintenance),
        new("slo-error-budget", "Uptime SLO error budget", "ميزانية التوقف حسب هدف الإتاحة",
            "Enter target availability (%) and period (days), one number per line.", "أدخل هدف الإتاحة (%) ثم مدة القياس بالأيام، في سطرين.",
            "99.9\n30", "Allowed downtime: 43.2 min", Budget),
        new("incident-availability", "Availability from downtime", "الإتاحة من فترات الانقطاع",
            "First line: total observation minutes. Then enter non-overlapping downtime durations in minutes.", "السطر الأول: إجمالي دقائق القياس. ثم أدخل مدة كل انقطاع غير متداخل بالدقائق.",
            "1440\n10\n20", "Availability: 97.9167%", Availability),
        new("latency-percentiles", "Latency percentiles", "مئينات زمن الاستجابة",
            "Enter one nonnegative latency sample in milliseconds per line.", "أدخل عينة زمن استجابة غير سالبة بالمللي ثانية في كل سطر.",
            "10\n20\n30\n40\n50", "P50: 30 ms", Percentiles),
        new("event-rate-buckets", "Event Rate by Time Bucket", "معدل الأحداث حسب الفترات",
            "Enter a bucket size in minutes (1–60), then one ISO 8601 timestamp with offset per line.",
            "أدخل مدة الفترة بالدقائق (1–60)، ثم توقيت ISO 8601 مع إزاحة في كل سطر.",
            "5\n2026-01-01T11:01:00Z\n2026-01-01T13:04:00+02:00\n2026-01-01T11:05:00Z",
            "2026-01-01T11:00:00Z: 2", EventBuckets),
        new("log-storage-sizing", "Log storage sizing", "تقدير سعة تخزين السجل",
            "Enter events per second, average bytes per event, and retention days, one value per line.", "أدخل عدد الأحداث في الثانية، ومتوسط البايت لكل حدث، ومدة الاحتفاظ بالأيام، كل قيمة في سطر.",
            "100\n200\n30", "51.84 GB", Storage),
        new("event-timeline-sort", "Sort event timeline", "ترتيب الخط الزمني للأحداث",
            "Enter one ISO 8601 timestamp with a UTC offset then a space and event text per line.", "أدخل وقت ISO 8601 مع إزاحة التوقيت، ثم مسافة ونص الحدث في كل سطر.",
            "2026-01-01T13:10:00+02:00 restored\n2026-01-01T11:00:00Z first alert",
            "2026-01-01T11:00:00.0000000+00:00 first alert", Timeline)
    ];

    private static string[] Lines(string input)
    {
        CheckLength(input);
        var lines = input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length > MaxLines)
            throw new FormatException("Use at most 10,000 nonempty lines.");
        return lines.Length != 0 ? lines : throw new FormatException("Provide at least one line.");
    }

    private static void CheckLength(string input)
    {
        if (string.IsNullOrWhiteSpace(input) || input.Length > MaxCharacters)
            throw new FormatException("Provide nonempty input up to 500,000 characters.");
    }

    private static XElement XmlRoot(string input)
    {
        CheckLength(input);
        try
        {
            using var text = new StringReader(input);
            using var xml = XmlReader.Create(text, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = MaxCharacters
            });
            return XDocument.Load(xml).Root ?? throw new FormatException("Missing XML document root.");
        }
        catch (XmlException ex)
        {
            throw new FormatException("Invalid XML or prohibited DTD.", ex);
        }
    }

    private static XElement? Child(XElement? element, string name) =>
        element?.Elements().FirstOrDefault(e => e.Name.LocalName == name);
    private static string Value(XElement? element, string name) => Child(element, name)?.Value.Trim() ?? "";
    private static void Add(Dictionary<string, long> counts, string key, long amount = 1) =>
        counts[key] = counts.GetValueOrDefault(key) + amount;
    private static string Counts(Dictionary<string, long> counts) =>
        string.Join("\n", counts.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal)
            .Take(50).Select(x => $"{x.Key}: {x.Value.ToString(Invariant)}"))
        + (counts.Count > 50 ? $"\n(+{counts.Count - 50} more categories)" : "");

    private static string DmarcReport(string input)
    {
        var root = XmlRoot(input);
        if (root.Name.LocalName != "feedback")
            throw new FormatException("Expected a DMARC feedback XML document.");
        var records = root.Elements().Where(e => e.Name.LocalName == "record").ToArray();
        if (records.Length == 0 || records.Length > MaxLines)
            throw new FormatException("Expected between one and 10,000 DMARC records.");
        var counts = new Dictionary<string, long>(StringComparer.Ordinal);
        long messages = 0, aligned = 0, unknown = 0;
        foreach (var record in records)
        {
            var row = Child(record, "row");
            var policy = Child(row, "policy_evaluated");
            if (!int.TryParse(Value(row, "count"), NumberStyles.None, Invariant, out var count) || count < 1)
                throw new FormatException("DMARC row count must be a positive integer.");
            var disposition = Value(policy, "disposition");
            Add(counts, disposition is "none" or "quarantine" or "reject" ? disposition : "unknown", count);
            messages += count;
            var dkim = Value(policy, "dkim");
            var spf = Value(policy, "spf");
            if (dkim == "pass" || spf == "pass") aligned += count;
            else if (dkim != "fail" || spf != "fail") unknown += count;
        }
        return $"Domain: {Value(Child(root, "policy_published"), "domain")}\nRecords: {records.Length}\nMessages: {messages}\nAligned pass: {aligned}\nAligned fail: {messages - aligned - unknown}\nAlignment unknown: {unknown}\nDisposition totals:\n{Counts(counts)}";
    }

    private static string Smtp(string input)
    {
        CheckLength(input);
        var code = input.Trim();
        var match = Regex.Match(code, @"\A([245])\.(0|[1-9][0-9]{0,2})\.(0|[1-9][0-9]{0,2})\z", RegexOptions.CultureInvariant, MatchTimeout);
        if (!match.Success)
            throw new FormatException("Use an enhanced SMTP status such as 5.1.1.");
        var status = match.Groups[1].Value switch { "2" => "Success", "4" => "Persistent transient failure", _ => "Permanent failure" };
        var subject = match.Groups[2].Value switch
        {
            "0" => "Other or undefined", "1" => "Addressing", "2" => "Mailbox", "3" => "Mail system",
            "4" => "Network and routing", "5" => "Mail delivery protocol", "6" => "Message content or media",
            "7" => "Security or policy", _ => "Unmapped subject"
        };
        var detail = (match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value) switch
        {
            ("2","0","0") => "Success with no more specific detail",
            ("5","1","1") => "Bad destination mailbox address",
            ("5","1","2") => "Bad destination system address",
            ("4" or "5","2","2") => "Mailbox full",
            ("4" or "5","3","4") => "Message too big for system",
            ("4","4","1") => "No answer from host",
            ("4","4","2") => "Bad connection",
            ("5","4","4") => "Unable to route",
            ("4","4","7") => "Delivery time expired",
            ("5","7","1") => "Delivery not authorized, message refused",
            _ => "Specific detail not included in this offline reference"
        };
        return $"{code} — {status}\nSubject: {subject}\nDetail: {detail}";
    }

    private static string Syslog(string input)
    {
        var lines = Lines(input);
        var severities = new Dictionary<string, long>(StringComparer.Ordinal);
        var facilities = new Dictionary<string, long>(StringComparer.Ordinal);
        var invalid = 0;
        foreach (var line in lines)
        {
            var end = line.IndexOf('>');
            if (line[0] != '<' || end is < 2 or > 4 ||
                !int.TryParse(line.AsSpan(1, end - 1), NumberStyles.None, Invariant, out var pri) || pri > 191)
            {
                invalid++;
                continue;
            }
            Add(severities, Severities[pri % 8]);
            Add(facilities, "Facility " + (pri / 8).ToString(Invariant));
        }
        return $"Parsed: {lines.Length - invalid}\nIgnored: {invalid}\nSeverity:\n{Counts(severities)}\nFacility:\n{Counts(facilities)}";
    }

    private static string Iis(string input)
    {
        var lines = Lines(input);
        var statuses = new Dictionary<string, long>(StringComparer.Ordinal);
        var methods = new Dictionary<string, long>(StringComparer.Ordinal);
        var statusIndex = -1;
        var methodIndex = -1;
        var fieldsCount = 0;
        var ignored = 0;
        var sawStatusField = false;
        foreach (var line in lines)
        {
            if (line.StartsWith("#Fields:", StringComparison.OrdinalIgnoreCase))
            {
                var fields = SplitWhitespace(line[8..]);
                fieldsCount = fields.Length;
                statusIndex = Array.FindIndex(fields, x => x.Equals("sc-status", StringComparison.OrdinalIgnoreCase));
                methodIndex = Array.FindIndex(fields, x => x.Equals("cs-method", StringComparison.OrdinalIgnoreCase));
                sawStatusField |= statusIndex >= 0;
            }
            else if (line[0] != '#')
            {
                var values = SplitWhitespace(line);
                if (statusIndex < 0 || values.Length != fieldsCount ||
                    !int.TryParse(values[statusIndex], NumberStyles.None, Invariant, out var status) || status is < 100 or > 599)
                {
                    ignored++;
                    continue;
                }
                Add(statuses, status.ToString(Invariant));
                if (methodIndex >= 0) Add(methods, values[methodIndex]);
            }
        }
        if (!sawStatusField) throw new FormatException("Missing the #Fields header with sc-status.");
        return $"Requests: {statuses.Values.Sum()}\nSkipped: {ignored}\nStatus codes:\n{Counts(statuses)}\nMethods:\n{Counts(methods)}";
    }

    private static string[] SplitWhitespace(string input) =>
        input.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);

    private static string Ssh(string input)
    {
        var lines = Lines(input);
        var accepted = 0;
        var failed = 0;
        var invalidUser = 0;
        var ignored = 0;
        foreach (var line in lines)
        {
            var m = Regex.Match(line, @"(?:^|\s)sshd(?:-session)?(?:\[\d+\])?: (Accepted|Failed|Invalid user) ", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking, MatchTimeout);
            if (!m.Success) ignored++;
            else if (m.Groups[1].Value == "Accepted") accepted++;
            else if (m.Groups[1].Value == "Failed") failed++;
            else invalidUser++;
        }
        return $"Accepted: {accepted}\nFailed: {failed}\nInvalid-user notices: {invalidUser}\nIgnored: {ignored}\nNotices may coincide with failed attempts.";
    }

    private static string WindowsEvents(string input)
    {
        var root = XmlRoot(input);
        XElement[] events = root.Name.LocalName switch
        {
            "Event" => [root],
            "Events" => root.Elements().Where(e => e.Name.LocalName == "Event").ToArray(),
            _ => []
        };
        if (events.Length is 0 or > MaxLines) throw new FormatException("Expected 1–10,000 Event elements.");
        var counts = new Dictionary<string, long>(StringComparer.Ordinal);
        var levels = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var ev in events)
        {
            var system = Child(ev, "System") ?? throw new FormatException("Event is missing its System element.");
            var id = Value(system, "EventID");
            if (!uint.TryParse(id, NumberStyles.None, Invariant, out _)) throw new FormatException("Invalid EventID.");
            var provider = Child(system, "Provider")?.Attribute("Name")?.Value.Trim();
            Add(counts, $"{(string.IsNullOrEmpty(provider) ? "(unknown provider)" : provider)} / {id}");
            var level = Value(system, "Level") switch
            {
                "0" => "LogAlways", "1" => "Critical", "2" => "Error", "3" => "Warning",
                "4" => "Information", "5" => "Verbose", _ => "Unknown or custom"
            };
            Add(levels, level);
        }
        return $"Events: {events.Length}\nProvider / ID:\n{Counts(counts)}\nLevels:\n{Counts(levels)}";
    }

    private static string JsonLines(string input)
    {
        var lines = Lines(input);
        var levels = new Dictionary<string, long>(StringComparer.Ordinal);
        var invalid = 0;
        foreach (var line in lines)
        {
            try
            {
                using var doc = JsonDocument.Parse(line, new JsonDocumentOptions { MaxDepth = 32 });
                if (doc.RootElement.ValueKind != JsonValueKind.Object) { invalid++; continue; }
                var found = doc.RootElement.TryGetProperty("level", out var l) ||
                            doc.RootElement.TryGetProperty("severity", out l);
                var level = found && l.ValueKind == JsonValueKind.String ? (l.GetString() ?? "").Trim() : "";
                Add(levels, level.Length is > 0 and <= 32 && level.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_')
                    ? level.ToLowerInvariant() : "(unspecified)");
            }
            catch (JsonException) { invalid++; }
        }
        return $"Objects: {lines.Length - invalid}\nInvalid/non-object lines: {invalid}\nLevels:\n{Counts(levels)}";
    }

    private static string KeyValues(string input)
    {
        var lines = Lines(input);
        var totals = new Dictionary<string, long>(StringComparer.Ordinal);
        var pair = new Regex("""\G\s*([A-Za-z_][A-Za-z0-9_.-]{0,63})=(?:"(?:[^"\\]|\\.)*"|[^"\s]+)(?=\s|$)""",
            RegexOptions.CultureInvariant, MatchTimeout);
        var ignored = 0;
        foreach (var line in lines)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            var end = 0;
            try
            {
                foreach (Match match in pair.Matches(line))
                {
                    keys.Add(match.Groups[1].Value);
                    end = match.Index + match.Length;
                }
            }
            catch (RegexMatchTimeoutException) { end = 0; }
            if (end != line.Length) { ignored++; continue; }
            foreach (var key in keys) Add(totals, key);
        }
        return $"Records: {lines.Length - ignored}\nMalformed lines: {ignored}\nFields (records containing each key):\n{Counts(totals)}";
    }

    private static string Tally(string input)
    {
        var lines = Lines(input);
        var counts = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var m = Regex.Match(line, @"\A\[?([A-Za-z]+)(?:[\]\s:]|$)", RegexOptions.CultureInvariant, MatchTimeout);
            var label = m.Groups[1].Value.ToLowerInvariant() switch
            {
                "emerg" or "emergency" => "Emergency", "alert" => "Alert",
                "crit" or "critical" or "fatal" => "Critical", "err" or "error" => "Error",
                "warn" or "warning" => "Warning", "notice" => "Notice",
                "info" or "information" => "Info", "debug" or "trace" => "Debug", _ => "Unknown"
            };
            Add(counts, label);
        }
        return $"Lines: {lines.Length}\n{Counts(counts)}";
    }

    private static string Scrub(string input)
    {
        CheckLength(input);
        try
        {
            var output = Regex.Replace(input,
                @"[A-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[A-Z0-9-]+(?:\.[A-Z0-9-]+)+",
                "[EMAIL]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeout);
            output = Regex.Replace(output,
                @"(?<![A-Za-z0-9])(?:[A-Fa-f0-9]*:){2,8}[A-Fa-f0-9:.]*(?:%[A-Za-z0-9_.-]+)?",
                m =>
                {
                    var candidate = m.Value.TrimEnd('.');
                    if (IPAddress.TryParse(candidate, out var address) &&
                        address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                        return "[IP]" + m.Value[candidate.Length..];
                    return m.Value;
                }, RegexOptions.CultureInvariant, MatchTimeout);
            return Regex.Replace(output,
                @"(?<![A-Za-z0-9_.])(?:[0-9]{1,3}\.){3}[0-9]{1,3}(?![0-9]|\.[0-9])",
                m => IPAddress.TryParse(m.Value, out _) ? "[IP]" : m.Value,
                RegexOptions.CultureInvariant, MatchTimeout);
        }
        catch (RegexMatchTimeoutException ex)
        {
            throw new FormatException("Could not scrub reliably; use a shorter excerpt.", ex);
        }
    }

    private static DateTimeOffset OffsetTimestamp(string value)
    {
        string[] formats = ["yyyy-MM-dd'T'HH:mm:ss.FFFFFFFzzz", "yyyy-MM-dd'T'HH:mm:sszzz", "yyyy-MM-dd'T'HH:mmzzz",
            "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'", "yyyy-MM-dd'T'HH:mm:ss'Z'", "yyyy-MM-dd'T'HH:mm'Z'"];
        if (!DateTimeOffset.TryParseExact(value.Trim(), formats, Invariant, DateTimeStyles.AssumeUniversal, out var time))
            throw new FormatException("Use ISO 8601 timestamps with Z or a UTC offset.");
        return time.ToUniversalTime();
    }

    private static string Maintenance(string input)
    {
        var lines = Lines(input);
        if (lines.Length != 2) throw new FormatException("Enter exactly two windows.");
        var first = Window(lines[0]);
        var second = Window(lines[1]);
        var start = first.Start > second.Start ? first.Start : second.Start;
        var end = first.End < second.End ? first.End : second.End;
        return $"First window: {Fmt((first.End - first.Start).TotalMinutes)} min\nSecond window: {Fmt((second.End - second.Start).TotalMinutes)} min\nOverlap: {Fmt(Math.Max(0, (end - start).TotalMinutes))} min";
    }

    private static (DateTimeOffset Start, DateTimeOffset End) Window(string line)
    {
        var fields = line.Split(',');
        if (fields.Length != 2) throw new FormatException("Separate start and end with one comma.");
        var start = OffsetTimestamp(fields[0]);
        var end = OffsetTimestamp(fields[1]);
        if (end <= start) throw new FormatException("Window end must be after start.");
        return (start, end);
    }

    private static string Fmt(double n) => n.ToString("0.####", Invariant);

    private static double Nonnegative(string s)
    {
        if (!double.TryParse(s, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, Invariant, out var value) ||
            !double.IsFinite(value) || value < 0 || value > 1e15)
            throw new FormatException("Use nonnegative numbers up to 10^15 and a decimal point if needed.");
        return value;
    }

    private static string Budget(string input)
    {
        var lines = Lines(input);
        if (lines.Length != 2) throw new FormatException("Enter target percent and period days.");
        var target = Nonnegative(lines[0]);
        var days = Nonnegative(lines[1]);
        if (target > 100 || days <= 0) throw new FormatException("Target must be 0–100% with a positive period.");
        return $"Allowed downtime: {Fmt(days * 1_440 * ((100 - target) / 100))} min";
    }

    private static string Availability(string input)
    {
        var values = Lines(input).Select(Nonnegative).ToArray();
        var total = values[0];
        var downtime = values.Skip(1).Sum();
        if (total <= 0 || downtime > total)
            throw new FormatException("Total must be positive; downtime must not exceed the observation period.");
        return $"Availability: {Fmt(100 * ((total - downtime) / total))}%\nDowntime: {Fmt(downtime)} min";
    }

    private static string Percentiles(string input)
    {
        var values = Lines(input).Select(Nonnegative).OrderBy(x => x).ToArray();
        double Rank(double quantile) => values[(int)Math.Ceiling(quantile * values.Length) - 1];
        return $"Samples: {values.Length} (nearest-rank)\nP50: {Fmt(Rank(0.50))} ms\nP95: {Fmt(Rank(0.95))} ms\nP99: {Fmt(Rank(0.99))} ms\nMin: {Fmt(values[0])} ms\nMax: {Fmt(values[^1])} ms";
    }

    private static string EventBuckets(string input)
    {
        var lines = Lines(input);
        if (lines.Length < 2 || !int.TryParse(lines[0], NumberStyles.None, Invariant, out int minutes) || minutes is < 1 or > 60)
            throw new FormatException("Enter a bucket size of 1–60 minutes and at least one timestamp.");
        var width = TimeSpan.FromMinutes(minutes).Ticks;
        var counts = lines.Skip(1).Select(t => OffsetTimestamp(t).UtcDateTime.Ticks)
            .GroupBy(t => t - t % width).OrderBy(g => g.Key).ToArray();
        if (counts.Length > 500) throw new FormatException("Use a larger bucket or a shorter time period (max 500 buckets).");
        return "UTC bucket starts (empty periods omitted)\n" + string.Join("\n",
            counts.Select(g => $"{new DateTime(g.Key, DateTimeKind.Utc):yyyy-MM-ddTHH:mm:ssZ}: {g.Count()}"));
    }

    private static string Storage(string input)
    {
        var lines = Lines(input);
        if (lines.Length != 3) throw new FormatException("Enter events/second, bytes/event, and retention days.");
        var volume = Nonnegative(lines[0]) * Nonnegative(lines[1]) * Nonnegative(lines[2]) * 86_400;
        return $"Estimated uncompressed storage: {Fmt(volume / 1e9)} GB\nBinary estimate: {Fmt(volume / (1L << 30))} GiB\nExcludes indices, replication, compression and headroom.";
    }

    private static string Timeline(string input)
    {
        var sorted = Lines(input).Select(line =>
        {
            var space = line.IndexOfAny([' ', '\t']);
            if (space <= 0 || string.IsNullOrWhiteSpace(line[(space + 1)..]))
                throw new FormatException("Each line needs a timestamp followed by event text.");
            return (Time: OffsetTimestamp(line[..space]), Detail: line[(space + 1)..].Trim());
        }).OrderBy(x => x.Time);
        return string.Join("\n", sorted.Select(x => $"{x.Time.ToString("O", Invariant)} {x.Detail}"));
    }
}
