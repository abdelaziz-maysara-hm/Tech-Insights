using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace NetSecAtlas.Core;

internal static class DataTools
{
    private const int MaxInput = 128 * 1024;
    private const int MaxOutput = 300_000;
    private const int MaxLines = 10000;
    private const int MaxColumns = 128;
    private const string Separator = "\n---\n";
    private static readonly JsonSerializerOptions Pretty = new() { WriteIndented = true, MaxDepth = 32 };

    public static IReadOnlyList<OfflineTool> Items { get; } =
    [
        Tool("json-format", "JSON Format & Validate", "تنسيق JSON والتحقق منه", "Paste one JSON document (up to 32 levels deep).", "ألصق مستند JSON واحدًا (حتى ٣٢ مستوى).", "{\"name\":\"atlas\"}", "\"name\": \"atlas\"", FormatJson),
        Tool("json-compare", "JSON Compare", "مقارنة JSON", "Paste two JSON documents separated by a line containing ---; ignores object order, not array order or numeric spelling.", "ألصق مستندي JSON وبينهما سطر ---؛ يتجاهل ترتيب المفاتيح لا ترتيب المصفوفات أو صيغة الأعداد.", "{\"a\":1}\n---\n{\"a\":2}", "/a: changed", CompareJson),
        Tool("csv-json", "CSV to JSON", "تحويل CSV إلى JSON", "Paste comma-separated values with unique column headers. Values remain strings.", "ألصق CSV بعناوين أعمدة فريدة. تبقى القيم نصوصًا.", "host,port\nexample.test,443", "\"host\": \"example.test\"", CsvJson),
        Tool("csv-profile", "CSV Profile", "إحصاءات أعمدة CSV", "Paste CSV with headers to count empty and distinct values by column.", "ألصق CSV بعناوين الأعمدة لحساب القيم الفارغة والمختلفة.", "host,site\nalpha,\nbeta,west", "site: empty=1", ProfileCsv),
        Tool("tsv-columns", "TSV Column Selector", "اختيار أعمدة TSV", "First line: desired column names, separated by tabs. Next lines: TSV starting with its headers.", "السطر الأول: أسماء الأعمدة المطلوبة مفصولة بعلامات تبويب. السطور التالية: بيانات TSV تبدأ بالعناوين.", "port\nhost\tport\nexample.test\t443", "port\n443", SelectTsv),
        Tool("xml-format", "XML Format & Validate", "تنسيق XML والتحقق منه", "Paste XML. DTDs and external entities are prohibited.", "ألصق XML. تعريفات DTD والكيانات الخارجية غير مسموح بها.", "<root><host>example.test</host></root>", "  <host>", FormatXml),
        Tool("ini-parser", "INI Section Parser", "قارئ أقسام INI", "Paste INI with section headers and key=value lines. Duplicate keys are rejected.", "ألصق INI بعناوين أقسام وأسطر مفتاح=قيمة. تُرفض المفاتيح المكررة.", "[app]\nname=Atlas", "\"app\"", ParseIni),
        Tool("hosts-validator", "Windows Hosts File Validator", "التحقق من ملف Hosts في ويندوز", "Paste hosts-file text. Checks IP syntax, DNS labels and conflicting assignments without saving or resolving anything.", "ألصق نص ملف Hosts للتحقق من العناوين والأسماء والتعارضات؛ لا يكتب ملفات ولا يستعلم عن الشبكة.", "127.0.0.1 localhost\n::1 localhost", "2 valid mapping", ValidateHosts),
        Tool("url-components", "URL Component Parser", "تحليل مكونات الرابط", "Paste one absolute HTTP or HTTPS URL. No request is sent.", "ألصق رابط HTTP أو HTTPS كاملاً. لا تُرسل أي طلبات شبكة.", "https://example.test:8443/a%20b?q=1#part", "Port: 8443", ParseUrl),
        Tool("line-cleanup", "Sort & Deduplicate Lines", "ترتيب السطور وحذف التكرار", "Paste lines. Removes blank lines and surrounding whitespace, then sorts using case-sensitive ordinal order.", "ألصق السطور. يحذف السطور الفارغة والمسافات الطرفية، ثم يرتبها مع مراعاة حالة الأحرف.", "beta\nalpha\nbeta", "alpha\nbeta", CleanLines),
        Tool("list-diff", "Two-List Difference", "الفرق بين قائمتين", "Paste two lists separated by a line containing ---. Compares nonblank trimmed lines, case-sensitively.", "ألصق قائمتين بينهما سطر ---؛ يقارن السطور غير الفارغة بعد إزالة المسافات الطرفية ومع مراعاة حالة الأحرف.", "alpha\nbeta\n---\nbeta\ngamma", "Only in A (1):\nalpha", CompareLists),
        Tool("unicode-inspector", "Unicode Code Point Inspector", "فحص محارف Unicode", "Paste text to inspect Unicode code points, categories, offsets and invisible characters (up to 256 code points).", "ألصق نصًا لفحص قيم المحارف وفئاتها ومواقعها والمحارف غير المرئية (حتى ٢٥٦ محرفًا).", "A é", "U+0041", InspectUnicode),
        Tool("guid-batch", "GUID Batch Generator", "توليد مجموعة معرفات GUID", "Enter how many random GUIDs to generate (1–100).", "أدخل عدد معرّفات GUID العشوائية المطلوبة (١ إلى ١٠٠).", "3", "3 GUIDs", GenerateGuids),
        Tool("semver-compare", "Semantic Version Compare", "مقارنة الإصدارات الدلالية", "Enter two SemVer 2.0 versions on separate lines; build metadata does not affect precedence.", "أدخل إصدارين بنمط SemVer 2.0 في سطرين؛ معلومات البناء لا تؤثر على الترتيب.", "1.2.0-rc.1\n1.2.0", "1.2.0-rc.1 < 1.2.0", CompareSemver),
        Tool("byte-size", "Byte Size Converter", "تحويل وحدات سعة البيانات", "Enter a nonnegative size, such as 1.5 GiB. Supports B, kB…TB and KiB…TiB.", "أدخل سعة غير سالبة، مثل 1.5 GiB. يدعم B والوحدات العشرية والثنائية حتى تيرا.", "1 MiB", "Bytes: 1048576", ConvertSize),
        Tool("http-header-fields", "HTTP Header Fields", "تحليل حقول ترويسات HTTP", "Paste an HTTP header block without its body. Authorization and cookie values are hidden.", "ألصق ترويسات HTTP من دون جسم الرسالة. تُخفى قيم المصادقة وملفات تعريف الارتباط.", "HTTP/1.1 200 OK\nContent-Type: text/plain\nSet-Cookie: a=1", "set-cookie: [redacted]", ParseHttpHeaders),
        Tool("http-status-reference", "HTTP Status Quick Reference", "مرجع رموز حالة HTTP", "Enter a three-digit HTTP status code to look up its registered name and status class.", "أدخل رمز حالة HTTP مكونًا من ثلاثة أرقام لمعرفة الاسم المسجل والفئة.", "429", "Too Many Requests", ReadHttpStatus)
    ];

    private static OfflineTool Tool(string id, string en, string ar, string inputEn, string inputAr, string sample, string expected, Func<string,string> run) =>
        new(id, en, ar, inputEn, inputAr, sample, expected, input =>
        {
            if (input.Length > MaxInput) throw new FormatException("Input is too large (128 KiB character limit).");
            return CheckOutput(run(input));
        });

    private static string CheckOutput(string output) =>
        output.Length <= MaxOutput ? output : throw new FormatException("The result exceeds the 300,000 character limit.");

    private static string[] Lines(string input)
    {
        var split = input.ReplaceLineEndings("\n").Split('\n');
        if (split.Length > MaxLines) throw new FormatException("More than 10,000 lines.");
        return split;
    }

    private static (string Left, string Right) SplitInput(string input)
    {
        var parts = ("\n" + input.ReplaceLineEndings("\n") + "\n").Split(Separator, 3, StringSplitOptions.None);
        if (parts.Length != 2 || Lines(input).Count(line => line == "---") != 1)
            throw new FormatException("Separate the two inputs with exactly one line containing ---.");
        return (parts[0].Trim('\n'), parts[1].Trim('\n'));
    }

    private static JsonDocument ReadJson(string data)
    {
        JsonDocument? document = null;
        try
        {
            document = JsonDocument.Parse(data, new JsonDocumentOptions { MaxDepth = 32 });
            DecodeStrings(document.RootElement);
            return document;
        }
        catch (JsonException ex)
        {
            document?.Dispose();
            throw new FormatException($"Invalid JSON at line {(ex.LineNumber ?? 0) + 1}, byte {(ex.BytePositionInLine ?? 0) + 1}.");
        }
        catch (InvalidOperationException)
        {
            document?.Dispose();
            throw new FormatException("JSON contains an invalid Unicode string.");
        }

        static void DecodeStrings(JsonElement item)
        {
            switch (item.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var property in item.EnumerateObject())
                    {
                        _ = property.Name;
                        DecodeStrings(property.Value);
                    }
                    break;
                case JsonValueKind.Array:
                    foreach (var child in item.EnumerateArray()) DecodeStrings(child);
                    break;
                case JsonValueKind.String:
                    _ = item.GetString();
                    break;
            }
        }
    }

    private static string FormatJson(string input)
    {
        using var json = ReadJson(input);
        return JsonSerializer.Serialize(json.RootElement, Pretty);
    }

    private static string CompareJson(string input)
    {
        var (a, b) = SplitInput(input);
        using var left = ReadJson(a);
        using var right = ReadJson(b);
        ValidateUniqueKeys(left.RootElement);
        ValidateUniqueKeys(right.RootElement);
        var changes = new List<string>();
        const int maxChanges = 500;
        Walk(left.RootElement, right.RootElement, "");
        return changes.Count == 0 ? "No differences." : string.Join("\n", changes) +
            (changes.Count == maxChanges ? "\nResult capped at 500 differences." : "");

        void Walk(JsonElement l, JsonElement r, string path)
        {
            if (changes.Count >= maxChanges) return;
            if (l.ValueKind != r.ValueKind) Report(path, "type changed");
            else if (l.ValueKind == JsonValueKind.Object)
            {
                var lp = l.EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
                var rp = r.EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
                foreach (var name in lp.Keys.Union(rp.Keys).Order(StringComparer.Ordinal))
                {
                    if (changes.Count >= maxChanges) break;
                    var child = BoundedPath(path, name.Replace("~", "~0").Replace("/", "~1"));
                    if (!lp.TryGetValue(name, out var lv)) Report(child, "added");
                    else if (!rp.TryGetValue(name, out var rv)) Report(child, "removed");
                    else Walk(lv, rv, child);
                }
            }
            else if (l.ValueKind == JsonValueKind.Array)
            {
                int size = Math.Max(l.GetArrayLength(), r.GetArrayLength());
                var li = l.EnumerateArray(); var ri = r.EnumerateArray();
                for (int i = 0; i < size && changes.Count < maxChanges; i++)
                {
                    bool hasL = li.MoveNext(), hasR = ri.MoveNext();
                    string child = BoundedPath(path, i.ToString(CultureInfo.InvariantCulture));
                    if (!hasL) Report(child, "added");
                    else if (!hasR) Report(child, "removed");
                    else Walk(li.Current, ri.Current, child);
                }
            }
            else if (l.ValueKind == JsonValueKind.String ? l.GetString() != r.GetString() : l.GetRawText() != r.GetRawText())
                Report(path, "changed");
        }

        static string BoundedPath(string path, string child)
        {
            // A large ancestor key must not be copied for every descendant.
            if (path.Length >= 500) return path;
            string result = path + "/" + child[..Math.Min(500, child.Length)];
            return result.Length < 500 ? result : result[..499] + "…";
        }

        void Report(string path, string detail)
        {
            path = path.Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
            if (path.Length > 500) path = path[..500] + "…";
            changes.Add((path == "" ? "(root)" : path) + ": " + detail);
        }
    }

    private static void ValidateUniqueKeys(JsonElement item)
    {
        if (item.ValueKind == JsonValueKind.Object)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in item.EnumerateObject())
            {
                if (!seen.Add(property.Name)) throw new FormatException("Comparison requires unique JSON object keys.");
                ValidateUniqueKeys(property.Value);
            }
        }
        else if (item.ValueKind == JsonValueKind.Array)
            foreach (var child in item.EnumerateArray()) ValidateUniqueKeys(child);
    }

    private static (string[] Headers, List<string[]> Rows) ReadTable(string input, char delimiter)
    {
        var rows = new List<string[]>();
        var row = new List<string>();
        var field = new StringBuilder();
        bool quoted = false, closed = false;
        input = input.TrimStart('\uFEFF');
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (quoted)
            {
                if (c != '"') field.Append(c);
                else if (i + 1 < input.Length && input[i + 1] == '"') { field.Append('"'); i++; }
                else { quoted = false; closed = true; }
            }
            else if (c == delimiter) EndField();
            else if (c is '\r' or '\n')
            {
                if (c == '\r' && i + 1 < input.Length && input[i + 1] == '\n') i++;
                EndRow();
            }
            else if (closed) throw new FormatException("Unexpected character after a quoted field.");
            else if (c == '"')
            {
                if (field.Length != 0) throw new FormatException("Unexpected quote in an unquoted field.");
                quoted = true;
            }
            else field.Append(c);
        }
        if (quoted) throw new FormatException("A quoted field was not closed.");
        if (row.Count > 0 || field.Length > 0 || closed) EndRow();
        if (rows.Count == 0) throw new FormatException("The table needs a header row.");
        var headers = rows[0];
        rows.RemoveAt(0);
        if (headers.Any(string.IsNullOrWhiteSpace) || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length)
            throw new FormatException("Column names must be nonempty and unique.");
        var wrong = rows.FindIndex(cells => cells.Length != headers.Length);
        if (wrong != -1) throw new FormatException($"Row {wrong + 2} has a different column count than the header.");
        return (headers, rows);

        void EndField()
        {
            if (row.Count >= MaxColumns) throw new FormatException("More than 128 columns.");
            row.Add(field.ToString()); field.Clear(); closed = false;
        }

        void EndRow()
        {
            if (rows.Count >= MaxLines) throw new FormatException("More than 10,000 rows.");
            EndField();
            rows.Add(row.ToArray()); row.Clear();
        }
    }

    private static string CsvJson(string input)
    {
        var (headers, rows) = ReadTable(input, ',');
        using var output = new MemoryStream();
        using (var writer = new Utf8JsonWriter(output, new JsonWriterOptions { Indented = true }))
        {
            writer.WriteStartArray();
            foreach (var row in rows)
            {
                writer.WriteStartObject();
                for (int i = 0; i < headers.Length; i++)
                {
                    writer.WriteString(headers[i], row[i]);
                    if (writer.BytesCommitted + writer.BytesPending > MaxOutput)
                        throw new FormatException("The JSON result is too large.");
                }
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }
        return Encoding.UTF8.GetString(output.ToArray());
    }

    private static string ProfileCsv(string input)
    {
        var (headers, rows) = ReadTable(input, ',');
        return $"Rows: {rows.Count}\nColumns: {headers.Length}\n" +
            string.Join("\n", headers.Select((h, i) => $"{h}: empty={rows.Count(row => row[i].Length == 0)}, distinct nonempty={rows.Select(row => row[i]).Where(v => v.Length != 0).Distinct(StringComparer.Ordinal).Count()}"));
    }

    private static string SelectTsv(string input)
    {
        var normalized = input.ReplaceLineEndings("\n");
        int newline = normalized.IndexOf('\n');
        if (newline < 0) throw new FormatException("Add a selector line above the table.");
        var columns = normalized[..newline].Split('\t');
        var (headers, rows) = ReadTable(normalized[(newline + 1)..], '\t');
        if (columns.Length > MaxColumns || columns.Distinct().Count() != columns.Length) throw new FormatException("Select up to 128 unique columns.");
        var indices = columns.Select(c => Array.IndexOf(headers, c)).ToArray();
        if (indices.Contains(-1)) throw new FormatException("A requested column name does not exist.");
        return string.Join("\n", new[] { headers }.Concat(rows).Select(row => string.Join("\t", indices.Select(i => EscapeTsv(row[i])))));

        static string EscapeTsv(string value)
        {
            // Protect spreadsheet users from formula cells when they paste the generated TSV.
            if (value.AsSpan().TrimStart() is { IsEmpty: false } trimmed && "=+-@".Contains(trimmed[0])) value = "'" + value;
            return value.IndexOfAny(['\t', '\n', '\r', '"']) >= 0 ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
        }
    }

    private static string FormatXml(string input)
    {
        try
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = MaxInput
            };
            using var reader = XmlReader.Create(new StringReader(input), settings);
            // Inspect nesting before materializing; do not parse unbounded XML hierarchies.
            while (reader.Read()) if (reader.Depth > 32) throw new FormatException("XML exceeds 32 levels of nesting.");
            using var loader = XmlReader.Create(new StringReader(input), settings);
            var doc = XDocument.Load(loader, LoadOptions.PreserveWhitespace);
            return doc.Declaration is null ? doc.ToString() : doc.Declaration.ToString() + "\n" + doc;
        }
        catch (XmlException ex) { throw new FormatException($"Invalid or prohibited XML at line {ex.LineNumber}, column {ex.LinePosition}."); }
    }

    private static string ParseIni(string input)
    {
        var sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        var current = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        int lineNo = 0;
        foreach (var raw in Lines(input.TrimStart('\uFEFF')))
        {
            string line = raw.Trim(); lineNo++;
            if (line.Length == 0 || line[0] is ';' or '#') continue;
            if (line[0] == '[')
            {
                if (line[^1] != ']' || line[1..^1].Trim().Length == 0) throw new FormatException($"Invalid section on line {lineNo}.");
                var name = line[1..^1].Trim();
                if (!sections.TryGetValue(name, out var existing)) sections.Add(name, current = new(StringComparer.OrdinalIgnoreCase));
                else current = existing;
                continue;
            }
            if (sections.Count == 0) sections.Add("", current);
            int equals = line.IndexOf('=');
            if (equals <= 0) throw new FormatException($"Expected key=value on line {lineNo}.");
            string key = line[..equals].Trim(), value = line[(equals + 1)..].Trim();
            if (key.Length == 0 || !current.TryAdd(key, value)) throw new FormatException($"Missing or duplicate key on line {lineNo}.");
        }
        if (sections.Count == 0) throw new FormatException("No INI sections or keys were found.");
        return JsonSerializer.Serialize(sections, Pretty);
    }

    private static string ValidateHosts(string input)
    {
        var names = new Dictionary<(string Host, AddressFamily Family), IPAddress>();
        var errors = new List<string>();
        int count = 0, lineNo = 0;
        foreach (var raw in Lines(input.TrimStart('\uFEFF')))
        {
            lineNo++;
            var line = raw.Split('#', 2)[0];
            var cells = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (cells.Length == 0) continue;
            if (cells.Length < 2 || !IPAddress.TryParse(cells[0], out var ip) || cells[0].Contains('%') ||
                (ip.AddressFamily == AddressFamily.InterNetwork && cells[0] != ip.ToString()))
            {
                errors.Add($"Line {lineNo}: expected a standard IP address followed by host names."); continue;
            }
            foreach (var rawHost in cells.Skip(1))
            {
                var host = rawHost.EndsWith('.') ? rawHost[..^1] : rawHost;
                if (host.Length > 253 || host.Split('.').Any(p => p.Length is 0 or > 63 || p[0] == '-' || p[^1] == '-' || p.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-')))
                {
                    errors.Add($"Line {lineNo}: invalid host name."); break;
                }
                var key = (host.ToLowerInvariant(), ip.AddressFamily);
                if (names.TryGetValue(key, out var previous) && !previous.Equals(ip))
                {
                    errors.Add($"Line {lineNo}: conflicting address for {host}."); break;
                }
                names[key] = ip; count++;
            }
        }
        if (errors.Count != 0)
            throw new FormatException(string.Join("\n", errors.Take(20)) + (errors.Count > 20 ? $"\n{errors.Count - 20} more invalid line(s)." : ""));
        if (count == 0) throw new FormatException("No host mappings were found.");
        return $"{count} valid mapping(s). No IP or name was looked up.";
    }

    private static string ParseUrl(string input)
    {
        var value = input.Trim();
        if (value.Any(c => char.IsWhiteSpace(c) || char.IsControl(c) || c == '\\') ||
            !Regex.IsMatch(value, @"\Ahttps?://[^/]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(200)) ||
            !Uri.TryCreate(value, UriKind.Absolute, out var uri) || !uri.IsWellFormedOriginalString() || uri.Scheme is not ("http" or "https") || uri.Host.Length == 0)
            throw new FormatException("Enter a valid absolute HTTP(S) URL (encode spaces as %20).");
        return $"Scheme: {uri.Scheme}\nHost: {uri.IdnHost}\nPort: {uri.Port}\nPath: {uri.AbsolutePath}\nQuery: {uri.Query.TrimStart('?')}\nFragment: {uri.Fragment.TrimStart('#')}\nUser info: {(uri.UserInfo.Length == 0 ? "(none)" : "[redacted]")}";
    }

    private static IEnumerable<string> TrimmedLines(string text) => Lines(text).Select(l => l.Trim()).Where(l => l.Length != 0);
    private static string CleanLines(string input) => string.Join("\n", TrimmedLines(input).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));

    private static string CompareLists(string input)
    {
        var (left, right) = SplitInput(input);
        var l = TrimmedLines(left).ToHashSet(StringComparer.Ordinal);
        var r = TrimmedLines(right).ToHashSet(StringComparer.Ordinal);
        var a = l.Except(r, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var b = r.Except(l, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        return $"Only in A ({a.Length}):\n{string.Join("\n", a)}\n\nOnly in B ({b.Length}):\n{string.Join("\n", b)}\n\nShared: {l.Count - a.Length}";
    }

    private static string InspectUnicode(string input)
    {
        if (input.Length == 0) throw new FormatException("Enter at least one character.");
        int offset = 0, count = 0;
        var result = new StringBuilder("UTF-16 offset | Code point | Category | Character\n");
        foreach (var rune in input.EnumerateRunes())
        {
            if (++count > 256) throw new FormatException("More than 256 Unicode code points.");
            if (Rune.DecodeFromUtf16(input.AsSpan(offset), out _, out _) != System.Buffers.OperationStatus.Done)
                throw new FormatException($"Invalid UTF-16 sequence at offset {offset}.");
            var category = Rune.GetUnicodeCategory(rune);
            bool invisible = category is UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator
                or UnicodeCategory.ParagraphSeparator or UnicodeCategory.SpaceSeparator or UnicodeCategory.NonSpacingMark
                or UnicodeCategory.EnclosingMark or UnicodeCategory.SpacingCombiningMark;
            result.Append($"{offset} | U+{rune.Value:X4} | {category} | {(invisible ? "(invisible or combining)" : rune.ToString())}\n");
            offset += rune.Utf16SequenceLength;
        }
        return result.ToString().TrimEnd();
    }

    private static string GenerateGuids(string input)
    {
        if (!int.TryParse(input.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var count) || count is < 1 or > 100)
            throw new FormatException("Enter a whole number from 1 to 100.");
        return $"{count} GUIDs\n" + string.Join("\n", Enumerable.Range(0, count).Select(_ => Guid.NewGuid().ToString("D")));
    }

    private static string CompareSemver(string input)
    {
        var versions = TrimmedLines(input).ToArray();
        if (versions.Length != 2) throw new FormatException("Enter exactly two versions on separate lines.");
        var a = Parse(versions[0]); var b = Parse(versions[1]);
        int comparison = 0;
        for (int i = 1; i <= 3 && comparison == 0; i++) comparison = Numeric(a.Groups[i].Value, b.Groups[i].Value);
        if (comparison == 0)
        {
            var pa = a.Groups[4].Value; var pb = b.Groups[4].Value;
            if (pa.Length == 0 || pb.Length == 0) comparison = (pa.Length == 0).CompareTo(pb.Length == 0);
            else
            {
                var la = pa.Split('.'); var lb = pb.Split('.');
                for (int i = 0; i < Math.Min(la.Length, lb.Length) && comparison == 0; i++)
                {
                    bool na = la[i].All(char.IsAsciiDigit), nb = lb[i].All(char.IsAsciiDigit);
                    comparison = na && nb ? Numeric(la[i], lb[i]) : na != nb ? nb.CompareTo(na) : StringComparer.Ordinal.Compare(la[i], lb[i]);
                }
                if (comparison == 0) comparison = la.Length.CompareTo(lb.Length);
            }
        }
        return $"{versions[0]} {(comparison < 0 ? "<" : comparison > 0 ? ">" : "=")} {versions[1]}";

        static int Numeric(string a, string b) => a.Length == b.Length ? StringComparer.Ordinal.Compare(a,b) : a.Length.CompareTo(b.Length);
        static Match Parse(string value)
        {
            if (value.Length > 256) throw new FormatException("A version exceeds 256 characters.");
            var parsed = Regex.Match(value, @"\A(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(?:-([0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?(?:\+[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?\z", RegexOptions.NonBacktracking);
            if (!parsed.Success || parsed.Groups[4].Value.Split('.').Any(s => s.Length > 1 && s[0] == '0' && s.All(char.IsAsciiDigit)))
                throw new FormatException("Invalid SemVer 2.0 version.");
            return parsed;
        }
    }

    private static string ConvertSize(string input)
    {
        if (input.Length > 64) throw new FormatException("The size expression is too long.");
        var match = Regex.Match(input.Trim(), @"\A([0-9]{1,18}(?:\.[0-9]{1,9})?)\s*(B|kB|MB|GB|TB|KiB|MiB|GiB|TiB)\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!match.Success) throw new FormatException("Use a size such as 500 MB or 1.5 MiB.");
        string unit = match.Groups[2].Value.ToUpperInvariant();
        int exponent = unit == "B" ? 0 : "KMGT".IndexOf(unit[0]) + 1;
        decimal factor = unit.Length == 3 ? 1024 : 1000;
        decimal bytes = decimal.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        try { for (int i = 0; i < exponent; i++) bytes *= factor; }
        catch (OverflowException) { throw new FormatException("The byte size exceeds the supported range."); }
        if (bytes >= 1_000_000_000_000_000_000_000m) throw new FormatException("The byte size exceeds the supported range.");
        return $"Bytes: {Number(bytes)}\nkB: {Number(bytes / 1000)}\nKiB: {Number(bytes / 1024)}\nMB: {Number(bytes / 1000000)}\nMiB: {Number(bytes / 1048576)}\nGB: {Number(bytes / 1000000000)}\nGiB: {Number(bytes / 1073741824)}\nTB: {Number(bytes / 1000000000000)}\nTiB: {Number(bytes / 1099511627776)}";
        static string Number(decimal number) => number.ToString("0.########################", CultureInfo.InvariantCulture);
    }

    private static string ParseHttpHeaders(string input)
    {
        var lines = Lines(input);
        var fields = new List<string>();
        bool blank = false;
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (line.Length == 0) { blank = true; continue; }
            if (blank) throw new FormatException("Paste only the header block, without a message body.");
            if (i == 0 && Regex.IsMatch(line, @"\AHTTP/[0-9](?:\.[0-9])? [1-5][0-9]{2}(?: [^\p{C}]*)?\z", RegexOptions.NonBacktracking))
            {
                fields.Add("Status: " + line.Split(' ')[1]); continue;
            }
            if (i == 0 && Regex.IsMatch(line, @"\A[A-Z]{1,32} [^ \p{C}]+ HTTP/[0-9](?:\.[0-9])?\z", RegexOptions.NonBacktracking))
            {
                fields.Add("Method: " + line[..line.IndexOf(' ')]); continue;
            }
            if (i >= 512 && fields.Count >= 512) throw new FormatException("More than 512 HTTP header lines.");
            int at = line.IndexOf(':');
            if (at <= 0 || !line.AsSpan(0, at).ToString().All(c => char.IsAsciiLetterOrDigit(c) || "!#$%&'*+-.^_`|~".Contains(c)))
                throw new FormatException($"Invalid HTTP field name on line {i + 1}.");
            var name = line[..at].ToLowerInvariant();
            var value = line[(at + 1)..].Trim(' ', '\t');
            if (value.Any(c => char.IsControl(c) && c != '\t')) throw new FormatException($"Invalid control character on line {i + 1}.");
            if (name is "cookie" or "set-cookie" or "authorization" or "proxy-authorization" or "x-api-key" or "www-authenticate" or "proxy-authenticate"
                || name.EndsWith("-token", StringComparison.Ordinal)) value = "[redacted]";
            fields.Add(name + ": " + value);
        }
        if (fields.Count == 0) throw new FormatException("No HTTP header fields found.");
        return string.Join("\n", fields);
    }

    private static string ReadHttpStatus(string input)
    {
        var value = input.Trim();
        if (value.Length != 3 || !int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int status) || status is < 100 or > 599)
            throw new FormatException("Enter a status code from 100 through 599.");
        string kind = (status / 100) switch { 1 => "Informational", 2 => "Success", 3 => "Redirection", 4 => "Client error", _ => "Server error" };
        var known = status switch
        {
            // Names aligned with the IANA HTTP Status Code Registry; no network lookup at runtime.
            102 => "Processing", 103 => "Early Hints", 200 => "OK", 203 => "Non-Authoritative Information",
            207 => "Multi-Status", 208 => "Already Reported",
            226 => "IM Used", 306 => "(Unused)", 308 => "Permanent Redirect", 413 => "Content Too Large", 414 => "URI Too Long",
            416 => "Range Not Satisfiable", 418 => "(Unused)", 421 => "Misdirected Request", 422 => "Unprocessable Content",
            425 => "Too Early", 429 => "Too Many Requests", 431 => "Request Header Fields Too Large",
            451 => "Unavailable For Legal Reasons", 505 => "HTTP Version Not Supported", 506 => "Variant Also Negotiates", 507 => "Insufficient Storage",
            508 => "Loop Detected", 510 => "Not Extended (Obsoleted)", 511 => "Network Authentication Required",
            _ => DefinedStatus(status)
        };
        return $"{status}: {known}\nClass: {kind}";

        static string DefinedStatus(int status)
        {
            // Restrict enum aliases to the ranges with stable, standard entries.
            if (!Enum.IsDefined(typeof(HttpStatusCode), status)) return "Not listed in this offline reference";
            return Regex.Replace(((HttpStatusCode)status).ToString(), @"(?<=[a-z])(?=[A-Z])", " ", RegexOptions.CultureInvariant);
        }
    }
}
