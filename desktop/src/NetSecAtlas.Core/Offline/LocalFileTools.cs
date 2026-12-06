using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;

namespace NetSecAtlas.Core;

internal static class LocalFileTools
{
    const long MaxZip = 64L * 1024 * 1024;
    const int MaxFiles = 2_000;
    const string SshKey = "ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAIAABAgMEBQYHCAkKCwwNDg8QERITFBUWFxgZGhscHR4f sample";

    public static IReadOnlyList<OfflineTool> Items { get; } = [
        new("certificate-compare", "Certificate Comparison", "مقارنة شهادتين",
            "Paste two public PEM certificates.", "الصق شهادتين عامتين بصيغة PEM.",
            "", "Identical certificate: yes", CompareCertificates) { ExampleAction = () => WithCert((cert, _) => CompareCertificates(cert + "\n" + cert)) },
        new("pem-bundle-inventory", "PEM Certificate Bundle Inventory", "جرد حزمة شهادات PEM",
            "Paste a PEM bundle containing up to 30 public certificates; do not paste private keys.",
            "الصق حزمة PEM تحتوي على 30 شهادة عامة بحد أقصى. لا تلصق مفاتيح خاصة.",
            "", "Certificates: 1", Bundle) { ExampleAction = () => WithCert((cert, _) => Bundle(cert)) },
        new("certificate-chain-layout", "Certificate Chain Layout", "ترتيب سلسلة الشهادات",
            "Paste public PEM certificates. Matches issuer names only; this is not trust validation.",
            "الصق الشهادات العامة بصيغة PEM. تُطابق أسماء المُصدرين فقط، دون تحقق من الثقة.",
            "", "Self-issued name", Layout) { ExampleAction = () => WithCert((cert, _) => Layout(cert)) },
        new("csr-certificate-match", "CSR and Certificate Key Match", "مطابقة مفتاح طلب التوقيع والشهادة",
            "Paste a PEM certificate and a PEM CSR. Supports RSA PKCS#1 and ECDSA request signatures, no private keys.",
            "الصق شهادة وطلب توقيع بصيغة PEM. يدعم توقيعي RSA PKCS#1 وECDSA ولا يقبل مفاتيح خاصة.",
            "", "Public keys match: yes", CsrMatch) { ExampleAction = () => WithCert((cert, csr) => CsrMatch(cert + "\n" + csr)) },
        new("ssh-public-key-fingerprint", "SSH Public Key Fingerprint", "بصمة مفتاح SSH العام",
            "Paste one OpenSSH public key line. Private keys are not accepted.",
            "الصق سطر مفتاح OpenSSH عام. لا تُقبل المفاتيح الخاصة.", SshKey, "SHA256:", i => KeyFingerprint(i)),
        new("known-hosts-inventory", "SSH Known Hosts Inventory", "جرد خوادم SSH المعروفة",
            "Paste known_hosts lines. Hashed host names stay hashed. Nothing is contacted.",
            "الصق أسطر known_hosts. تظل الأسماء المجزأة كما هي، ولا يُتّصل بأي خادم.",
            "lab.example " + SshKey, "lab.example", KnownHosts),
        FileEntry("file-signature", "File Signature Identifier", "التعرّف على نوع الملف من البصمة",
            "Choose a local file. Only its first bytes are read.", "اختر ملفًا محليًا. تُقرأ البايتات الأولى فقط.",
            "PNG", Signature, d => MakeFile(d, "sample.bin", [137,80,78,71,13,10,26,10])),
        FileEntry("file-time-properties", "File Size and UTC Timestamps", "حجم الملف وتوقيته بالتوقيت العالمي",
            "Choose a local file to see its byte size and filesystem timestamps.", "اختر ملفًا محليًا لعرض حجمه وتواريخ نظام الملفات.",
            "Bytes: 3", Properties, d => MakeFile(d, "sample.txt", [65,66,67])),
        FolderEntry("folder-inventory", "Folder Inventory Manifest", "جرد ملفات المجلد",
            "Choose a folder. Produces relative file names, byte counts and UTC timestamps as JSON.",
            "اختر مجلدًا. تُعرض أسماء الملفات النسبية وأحجامها وأوقاتها بصيغة JSON.", "sample.txt", Manifest),
        new("folder-manifest-diff", "Folder Manifest Comparison", "مقارنة جرد مجلدين",
            "Paste two Folder Inventory JSON results separated by a line containing ---. Compares names and metadata, not contents.",
            "الصق جردين بصيغة JSON تفصل بينهما علامة --- في سطر مستقل. يقارن الأسماء والبيانات لا المحتوى.",
            "[{\"Path\":\"old.txt\",\"Bytes\":1,\"ModifiedUtc\":\"2026-01-01T00:00:00Z\"}]\n---\n[{\"Path\":\"new.txt\",\"Bytes\":2,\"ModifiedUtc\":\"2026-01-01T00:00:00Z\"}]", "Added: new.txt", ManifestDiff),
        FolderEntry("duplicate-file-finder", "Duplicate Files by Content", "كشف الملفات المكررة بالمحتوى",
            "Choose a local folder. Reports equal SHA-256 among same-size files; nothing is deleted.",
            "اختر مجلدًا محليًا. يبلّغ عن ملفات متساوية في الحجم والبصمة دون حذف شيء.", "copy.txt", Duplicates),
        FolderEntry("largest-files-report", "Largest Files Report", "تقرير أكبر الملفات",
            "Choose a local folder. Lists the 50 largest files by byte count.", "اختر مجلدًا محليًا. يعرض أكبر 50 ملفًا حسب الحجم.", "sample.txt", Largest),
        FileEntry("zip-contents-inventory", "ZIP Contents Inventory", "جرد محتويات ZIP",
            "Choose a ZIP (max 64 MiB). Lists archive entries without extracting or launching them.",
            "اختر ZIP بحجم لا يتجاوز 64 MiB. تُعرض محتوياته دون استخراجها أو تشغيلها.",
            "sample.txt", ZipInventory, d => { var p = Path.Combine(d,"sample.zip"); using var f = ZipFile.Open(p,ZipArchiveMode.Create); f.CreateEntry("sample.txt"); return p; }),
        FileEntry("text-file-newlines", "Text File Encoding Mark & Line Endings", "علامة ترميز الملف ونهايات السطور",
            "Choose a text file (max 1 MiB). Examines the BOM and counts CRLF, LF and CR; checks UTF-8 without a BOM.",
            "اختر ملفًا نصيًا لا يتجاوز 1 MiB. يفحص علامة الترميز ويعد نهايات السطور ويتحقق من UTF-8 دون العلامة.",
            "CRLF: 1", TextLines, d => MakeFile(d, "sample.txt", Encoding.UTF8.GetBytes("first\r\nsecond\n"))),
        FileEntry("pe-file-architecture", "Windows Executable Architecture", "معمارية ملف ويندوز التنفيذي",
            "Choose an EXE or DLL. Reads only the PE header; never runs the file or checks its signature.",
            "اختر EXE أو DLL. تُقرأ ترويسة PE دون تشغيل الملف أو التحقق من توقيعه.",
            "x64", PeArchitecture, d => {
                var bytes = new byte[152]; bytes[0] = (byte)'M'; bytes[1] = (byte)'Z'; bytes[0x3c] = 128;
                bytes[128] = (byte)'P'; bytes[129] = (byte)'E'; bytes[132] = 0x64; bytes[133] = 0x86;
                return MakeFile(d, "sample.exe", bytes);
            }),
    ];

    static OfflineTool FileEntry(string id, string en, string ar, string labelEn, string labelAr, string expected,
        Func<string, string> operation, Func<string, string> fixture) =>
        new(id, en, ar, labelEn, labelAr, "", expected, operation) {
            InputKind = OfflineInput.File, ExampleAction = () => WithScratch(dir => operation(fixture(dir)))
        };

    static OfflineTool FolderEntry(string id, string en, string ar, string labelEn, string labelAr, string expected,
        Func<string, string> operation) =>
        new(id, en, ar, labelEn, labelAr, "", expected, operation) {
            InputKind = OfflineInput.Directory,
            ExampleAction = () => WithScratch(dir => {
                MakeFile(dir, "sample.txt", [1,2,3]);
                MakeFile(dir, "copy.txt", [1,2,3]);
                return operation(dir);
            })
        };

    static string WithScratch(Func<string, string> run)
    {
        var dir = Directory.CreateTempSubdirectory("atlas-demo-");
        try { return run(dir.FullName); }
        finally { dir.Delete(recursive: true); }
    }

    static string MakeFile(string dir, string name, byte[] bytes)
    {
        var path = Path.Combine(dir, name);
        File.WriteAllBytes(path, bytes);
        return path;
    }

    static string WithCert(Func<string, string, string> run)
    {
        using var key = RSA.Create(2048);
        var req = new CertificateRequest("CN=atlas-demo.example", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var cert = req.CreateSelfSigned(DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddDays(30));
        return run(cert.ExportCertificatePem(), req.CreateSigningRequestPem());
    }

    static X509Certificate2Collection ReadCertificates(string input)
    {
        if (input.Contains("PRIVATE KEY", StringComparison.Ordinal)) throw new FormatException("Use public certificates only.");
        if (input.Split("-----BEGIN CERTIFICATE-----", StringSplitOptions.None).Length is < 2 or > 31)
            throw new FormatException("Provide 1–30 PEM certificates.");
        var certs = new X509Certificate2Collection();
        try { certs.ImportFromPem(input); return certs; }
        catch { Dispose(certs); throw; }
    }

    static void Dispose(X509Certificate2Collection certs) { foreach (var c in certs) c.Dispose(); }

    static string CompareCertificates(string input)
    {
        var certs = ReadCertificates(input);
        try
        {
            if (certs.Count != 2) throw new FormatException("Provide exactly two certificates.");
            var a = certs[0]; var b = certs[1];
            return $"Identical certificate: {(a.RawData.SequenceEqual(b.RawData) ? "yes" : "no")}\nSame public key: {(a.PublicKey.ExportSubjectPublicKeyInfo().SequenceEqual(b.PublicKey.ExportSubjectPublicKeyInfo()) ? "yes" : "no")}\n"
                + $"A: {a.Subject} | {a.GetCertHashString(HashAlgorithmName.SHA256)} | {a.NotAfter.ToUniversalTime():u}\n"
                + $"B: {b.Subject} | {b.GetCertHashString(HashAlgorithmName.SHA256)} | {b.NotAfter.ToUniversalTime():u}";
        }
        finally { Dispose(certs); }
    }

    static string Bundle(string input)
    {
        var certs = ReadCertificates(input);
        try { return $"Certificates: {certs.Count}\n" + string.Join("\n", certs.Cast<X509Certificate2>().Select((c, i) => $"{i + 1}. {c.Subject} | Serial {c.SerialNumber} | {c.NotAfter.ToUniversalTime():u}")); }
        finally { Dispose(certs); }
    }

    static string Layout(string input)
    {
        var certs = ReadCertificates(input);
        try
        {
            return "Issuer links by distinguished name only. Neither signatures nor trust are verified.\n" +
                string.Join("\n", certs.Cast<X509Certificate2>().Select((c, i) => {
                    var parents = certs.Cast<X509Certificate2>().Select((p, j) => (p, j))
                        .Where(x => x.j != i && x.p.SubjectName.RawData.SequenceEqual(c.IssuerName.RawData))
                        .Select(x => (x.j + 1).ToString(CultureInfo.InvariantCulture)).ToArray();
                    var hint = c.SubjectName.RawData.SequenceEqual(c.IssuerName.RawData) ? "Self-issued name" :
                        parents.Length == 0 ? "Issuer not in bundle" : "Possible issuer certificate(s): " + string.Join(", ", parents);
                    return $"{i + 1}. {c.Subject} → {c.Issuer} | {hint}";
                }));
        }
        finally { Dispose(certs); }
    }

    static string CsrMatch(string input)
    {
        var certs = ReadCertificates(input);
        try
        {
            if (certs.Count != 1) throw new FormatException("Provide exactly one certificate plus one CSR.");
            var csr = CertificateRequest.LoadSigningRequestPem(input, HashAlgorithmName.SHA256,
                CertificateRequestLoadOptions.Default, RSASignaturePadding.Pkcs1);
            bool match = csr.PublicKey.ExportSubjectPublicKeyInfo().SequenceEqual(certs[0].PublicKey.ExportSubjectPublicKeyInfo());
            return $"Public keys match: {(match ? "yes" : "no")}\nCertificate: {certs[0].Subject}\nCSR: {csr.SubjectName.Name}";
        }
        finally { Dispose(certs); }
    }

    static string KeyFingerprint(string input)
    {
        var bits = input.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (bits.Length < 2 || !bits[0].StartsWith("ssh-", StringComparison.Ordinal) &&
            !bits[0].StartsWith("ecdsa-", StringComparison.Ordinal) && !bits[0].StartsWith("sk-", StringComparison.Ordinal))
            throw new FormatException("Use an OpenSSH public key line.");
        if (bits[1].Length > 24_000) throw new FormatException("Public key data is too large.");
        byte[] bytes = Convert.FromBase64String(bits[1]);
        if (bytes.Length < 6) throw new FormatException("Invalid public-key record.");
        uint n = BinaryPrimitives.ReadUInt32BigEndian(bytes);
        if (n > 100 || n + 4 >= bytes.Length || Encoding.ASCII.GetString(bytes, 4, (int)n) != bits[0])
            throw new FormatException("The key type does not match the encoded public-key record.");
        return $"{bits[0]} SHA256:{Convert.ToBase64String(SHA256.HashData(bytes)).TrimEnd('=')}";
    }

    static string KnownHosts(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Where(l => !l.StartsWith('#')).Take(501).ToArray();
        if (lines.Length is 0 or > 500) throw new FormatException("Paste 1–500 known_hosts entries.");
        var output = new List<string>();
        foreach (var line in lines)
        {
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            int i = parts[0].StartsWith('@') ? 1 : 0;
            if (parts.Length < i + 3) throw new FormatException("A host entry is incomplete.");
            var host = parts[i].StartsWith('|') ? "(hashed host)" : parts[i];
            output.Add($"{host} {KeyFingerprint(parts[i+1] + " " + parts[i+2])}{(i == 1 ? " " + parts[0] : "")}");
        }
        return $"Entries: {output.Count}\n" + string.Join("\n", output);
    }

    static string Local(string raw)
    {
        var path = raw.Trim().Trim('"');
        if (!Path.IsPathFullyQualified(path) || path.StartsWith("\\\\") || path.StartsWith("//"))
            throw new FormatException("Choose a local absolute path. Network and device paths are not supported.");
        path = Path.GetFullPath(path);
        var drive = new DriveInfo(Path.GetPathRoot(path)!);
        if (OperatingSystem.IsWindows() && drive.DriveType is DriveType.Network or DriveType.NoRootDirectory)
            throw new FormatException("Network drives are not supported.");
        for (string? current = path; current != null; current = Path.GetDirectoryName(current))
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new FormatException("Links and reparse points are not supported.");
        return path;
    }

    static FileStream OpenFile(string raw) => File.OpenRead(Local(raw));

    static string Signature(string raw)
    {
        using var file = OpenFile(raw);
        Span<byte> b = stackalloc byte[16];
        int count = file.ReadAtLeast(b, b.Length, throwOnEndOfStream: false);
        var s = b[..count];
        var type = s.StartsWith(new byte[]{137,80,78,71,13,10,26,10}) ? "PNG" :
            s.StartsWith("%PDF-"u8) ? "PDF" :
            s.StartsWith(new byte[]{0xff,0xd8,0xff}) ? "JPEG" :
            s.StartsWith("GIF87a"u8) || s.StartsWith("GIF89a"u8) ? "GIF" :
            s.StartsWith(new byte[]{0x50,0x4b,0x03,0x04}) || s.StartsWith(new byte[]{0x50,0x4b,0x05,0x06}) ? "ZIP or ZIP-based format" :
            s.StartsWith(new byte[]{0x1f,0x8b}) ? "GZIP" :
            s.StartsWith("RIFF"u8) && count >= 12 && s[8..12].SequenceEqual("WEBP"u8) ? "WebP" :
            s.StartsWith("MZ"u8) ? "DOS/PE-family header" : "Unknown signature";
        return $"Signature: {type}\nFirst {count} bytes: {Convert.ToHexString(s)}\nA matching signature is not a safety or integrity check.";
    }

    static string Properties(string raw)
    {
        var f = new FileInfo(Local(raw));
        return $"Bytes: {f.Length}\nCreated (UTC): {f.CreationTimeUtc:u}\nModified (UTC): {f.LastWriteTimeUtc:u}\nAccessed (UTC): {f.LastAccessTimeUtc:u}\nAttributes: {f.Attributes}";
    }

    record Item(string Path, long Bytes, DateTime ModifiedUtc);

    static IReadOnlyList<FileInfo> Files(string path)
    {
        var root = new DirectoryInfo(path);
        var results = new List<FileInfo>();
        int seen = 0;
        foreach (var node in root.EnumerateFileSystemInfos("*", new EnumerationOptions {
            RecurseSubdirectories = true, MaxRecursionDepth = 16, AttributesToSkip = FileAttributes.ReparsePoint,
            IgnoreInaccessible = false
        }))
        {
            if (++seen > MaxFiles) throw new FormatException($"Choose a smaller folder (at most {MaxFiles} entries).");
            if (node is FileInfo file) results.Add(file);
        }
        return results.OrderBy(f => f.FullName, StringComparer.Ordinal).ToArray();
    }

    static string Manifest(string raw)
    {
        string path = Local(raw);
        return JsonSerializer.Serialize(Files(path).Select(f => new Item(Path.GetRelativePath(path, f.FullName), f.Length, f.LastWriteTimeUtc)),
            new JsonSerializerOptions { WriteIndented = true });
    }

    static string ManifestDiff(string input)
    {
        var halves = input.Replace("\r\n", "\n").Split("\n---\n", StringSplitOptions.None);
        if (halves.Length != 2) throw new FormatException("Separate the two manifests with a line containing ---.");
        Dictionary<string, Item> Parse(string text)
        {
            var rows = JsonSerializer.Deserialize<Item[]>(text, new JsonSerializerOptions { MaxDepth = 6 }) ?? [];
            if (rows.Length > MaxFiles || rows.Any(r => r is null || string.IsNullOrWhiteSpace(r.Path) || r.Bytes < 0) ||
                rows.Select(r => r.Path).Distinct(StringComparer.Ordinal).Count() != rows.Length)
                throw new FormatException("Invalid or duplicate manifest entries.");
            return rows.ToDictionary(r => r.Path, StringComparer.Ordinal);
        }
        var a = Parse(halves[0]); var b = Parse(halves[1]); var output = new List<string>();
        foreach (var path in a.Keys.Union(b.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            var before = a.GetValueOrDefault(path);
            var after = b.GetValueOrDefault(path);
            if (before is null) output.Add("Added: " + path);
            else if (after is null) output.Add("Removed: " + path);
            else if (before != after) output.Add("Changed: " + path);
        }
        return output.Count == 0 ? "No metadata differences." : string.Join("\n", output);
    }

    static string Duplicates(string raw)
    {
        string path = Local(raw);
        long budget = 512L * 1024 * 1024;
        var dup = new List<string>();
        foreach (var sizes in Files(path).GroupBy(f => f.Length).Where(g => g.Count() > 1))
        {
            var hashes = new List<(string Hash, string Name)>();
            foreach (var f in sizes)
            {
                using var stream = OpenFile(f.FullName);
                if (stream.Length > budget) throw new FormatException("Choose a smaller folder (at most 512 MiB to hash).");
                budget -= stream.Length;
                hashes.Add((Convert.ToHexString(SHA256.HashData(stream)), Path.GetRelativePath(path, f.FullName)));
            }
            foreach (var g in hashes.GroupBy(x => x.Hash).Where(g => g.Count() > 1))
                dup.Add(string.Join(" = ", g.Select(x => x.Name)));
        }
        return dup.Count == 0 ? "No duplicates found." : $"Duplicate groups: {dup.Count}\n" + string.Join("\n", dup);
    }

    static string Largest(string raw)
    {
        string path = Local(raw);
        var rows = Files(path).OrderByDescending(f => f.Length).Take(50).Select(f => $"{f.Length} B | {Path.GetRelativePath(path, f.FullName)}").ToArray();
        return rows.Length == 0 ? "No files found." : "Largest files (relative paths)\n" + string.Join("\n", rows);
    }

    static string ZipInventory(string raw)
    {
        using var file = OpenFile(raw);
        if (file.Length > MaxZip) throw new FormatException("The ZIP exceeds 64 MiB.");
        using var zip = new ZipArchive(file, ZipArchiveMode.Read);
        if (zip.Entries.Count > MaxFiles) throw new FormatException("The archive contains too many entries.");
        return $"Entries: {zip.Entries.Count}\n" + string.Join("\n", zip.Entries.Select(e => $"{e.Length} B | {e.CompressedLength} B compressed | {e.FullName}"));
    }

    static string TextLines(string raw)
    {
        using var file = OpenFile(raw);
        if (file.Length > 1_048_576) throw new FormatException("The file exceeds 1 MiB.");
        var bytes = new byte[file.Length];
        file.ReadExactly(bytes);
        var candidates = new Encoding[] { Encoding.UTF32, new UTF32Encoding(true, true, true), Encoding.UTF8, Encoding.Unicode, Encoding.BigEndianUnicode };
        var bom = candidates.FirstOrDefault(e => e.GetPreamble().Length > 0 && bytes.AsSpan().StartsWith(e.GetPreamble()));
        string text = bom is null ? new UTF8Encoding(false, true).GetString(bytes) : bom.GetString(bytes, bom.GetPreamble().Length, bytes.Length - bom.GetPreamble().Length);
        int crlf = 0, lf = 0, cr = 0;
        for (int i = 0; i < text.Length; i++)
            if (text[i] == '\r') { if (i + 1 < text.Length && text[i+1] == '\n') { crlf++; i++; } else cr++; }
            else if (text[i] == '\n') lf++;
        return $"BOM: {bom?.WebName ?? "none (valid UTF-8)"}\nCRLF: {crlf}\nLF: {lf}\nCR: {cr}";
    }

    static string PeArchitecture(string raw)
    {
        using var file = OpenFile(raw);
        Span<byte> dos = stackalloc byte[64], pe = stackalloc byte[24];
        file.ReadExactly(dos);
        if (!dos[..2].SequenceEqual("MZ"u8)) throw new FormatException("No MZ header.");
        uint offset = BinaryPrimitives.ReadUInt32LittleEndian(dos[60..]);
        if (offset < dos.Length || offset > file.Length - pe.Length) throw new FormatException("Invalid PE offset.");
        file.Position = offset;
        file.ReadExactly(pe);
        if (!pe[..4].SequenceEqual(new byte[]{80,69,0,0})) throw new FormatException("No PE header.");
        ushort machine = BinaryPrimitives.ReadUInt16LittleEndian(pe[4..]);
        string name = machine switch { 0x014c => "x86", 0x8664 => "x64", 0xaa64 => "ARM64", 0x01c4 => "ARM32", _ => "Unknown" };
        return $"Architecture: {name} (0x{machine:X4})\nSections: {BinaryPrimitives.ReadUInt16LittleEndian(pe[6..])}\nHeader only; no execution, signature or safety check.";
    }
}
