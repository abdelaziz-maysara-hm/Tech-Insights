using System.Diagnostics;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace NetSecAtlas.Core;

public sealed record TlsFinding(Level Level, string Title, string Detail);
public sealed record TlsProtocolResult(string Name, bool Supported, string Detail);
public sealed record TlsChainCert(string Subject, string Issuer, DateTime NotBeforeUtc, DateTime NotAfterUtc, string Key, string Signature, string Thumbprint, string Status);

public sealed class TlsReport
{
    public string Host { get; init; } = "";
    public int Port { get; init; } = 443;
    public bool Connected { get; set; }
    public string Error { get; set; } = "";
    public string Protocol { get; set; } = "";
    public string Cipher { get; set; } = "";
    public string Alpn { get; set; } = "";
    public string RemoteIp { get; set; } = "";
    public long HandshakeMs { get; set; }
    public int CertsSentByServer { get; set; }
    public List<string> Sans { get; } = new();
    public List<TlsChainCert> Chain { get; } = new();
    public List<TlsProtocolResult> Protocols { get; } = new();
    public List<TlsFinding> Findings { get; } = new();
    public Level Overall => Findings.Any(f => f.Level == Level.Bad) ? Level.Bad : Findings.Any(f => f.Level is Level.Warn or Level.Unknown) ? Level.Warn : Level.Ok;
}

/// <summary>
/// TLS Checker: one full handshake (certificate chain, name, cipher, ALPN) plus one handshake per protocol version,
/// then plain-language findings for the usual "TLS error" causes. Only handshakes are made; no application data is sent.
/// </summary>
public static class TlsCheck
{
    /// <summary>Parses host, host:port, [v6]:port or a URL. Returns null for empty or invalid input.</summary>
    public static (string Host, int Port)? ParseTarget(string text)
    {
        var s = (text ?? "").Trim();
        if (s.Length == 0) return null;
        if (!Uri.TryCreate(s.Contains("://") ? s : "https://" + s, UriKind.Absolute, out var u) || string.IsNullOrEmpty(u.Host)) return null;
        var port = u.IsDefaultPort ? 443 : u.Port;
        if (port is < 1 or > 65535) return null;
        return (u.Host.Trim('[', ']').ToLowerInvariant(), port);
    }

#pragma warning disable SYSLIB0039 // TLS 1.0 and 1.1 are probed on purpose, to report whether a server still accepts them.
    public static readonly (string Name, SslProtocols Protocol)[] Versions =
    [
        ("TLS 1.3", SslProtocols.Tls13),
        ("TLS 1.2", SslProtocols.Tls12),
        ("TLS 1.1", SslProtocols.Tls11),
        ("TLS 1.0", SslProtocols.Tls),
    ];
#pragma warning restore SYSLIB0039

    public static string ProtocolName(SslProtocols p) => p switch
    {
        SslProtocols.Tls13 => "TLS 1.3",
        SslProtocols.Tls12 => "TLS 1.2",
#pragma warning disable SYSLIB0039
        SslProtocols.Tls11 => "TLS 1.1",
        SslProtocols.Tls => "TLS 1.0",
#pragma warning restore SYSLIB0039
        _ => p.ToString(),
    };

    public static async Task<TlsReport> CheckAsync(string host, int port, TimeSpan timeout, bool probeVersions = true, CancellationToken ct = default)
    {
        var report = new TlsReport { Host = host, Port = port };
        X509Certificate2? leaf = null;
        SslPolicyErrors errors = SslPolicyErrors.None;
        var chainStatus = new List<X509ChainStatusFlags>();
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(timeout);
            using var tcp = new TcpClient();
            await tcp.ConnectAsync(host, port, cts.Token).ConfigureAwait(false);
            report.RemoteIp = (tcp.Client.RemoteEndPoint as System.Net.IPEndPoint)?.Address.ToString() ?? "";
            var sw = Stopwatch.StartNew();
            await using var ssl = new SslStream(tcp.GetStream(), false);
            var options = new SslClientAuthenticationOptions
            {
                TargetHost = host,
                ApplicationProtocols = [SslApplicationProtocol.Http2, SslApplicationProtocol.Http11],
                CertificateRevocationCheckMode = X509RevocationMode.NoCheck,
                RemoteCertificateValidationCallback = (_, c, ch, e) =>
                {
                    errors = e;
                    if (c != null) leaf = new X509Certificate2(c);
                    if (ch != null)
                    {
                        // ExtraStore holds what the server sent (it usually includes the leaf itself).
                        var sent = ch.ChainPolicy.ExtraStore;
                        report.CertsSentByServer = sent.Count + (leaf != null && sent.Cast<X509Certificate2>().All(x => x.Thumbprint != leaf.Thumbprint) ? 1 : 0);
                        foreach (var el in ch.ChainElements)
                        {
                            var st = el.ChainElementStatus.Where(x => x.Status != X509ChainStatusFlags.NoError).Select(x => x.Status).ToList();
                            chainStatus.AddRange(st);
                            report.Chain.Add(Describe(el.Certificate, st.Count == 0 ? "OK" : string.Join(", ", st.Distinct())));
                        }
                        chainStatus.AddRange(ch.ChainStatus.Select(x => x.Status).Where(x => x != X509ChainStatusFlags.NoError));
                    }
                    return true; // inspect only: nothing is sent after the handshake
                },
            };
            await ssl.AuthenticateAsClientAsync(options, cts.Token).ConfigureAwait(false);
            report.HandshakeMs = sw.ElapsedMilliseconds;
            report.Connected = true;
            report.Protocol = ProtocolName(ssl.SslProtocol);
            try { report.Cipher = ssl.NegotiatedCipherSuite.ToString(); } catch { report.Cipher = ""; }
            report.Alpn = ssl.NegotiatedApplicationProtocol.Protocol.Length > 0 ? ssl.NegotiatedApplicationProtocol.ToString() : "";
            if (leaf != null)
                report.Sans.AddRange(leaf.Extensions.OfType<X509SubjectAlternativeNameExtension>().SelectMany(x => x.EnumerateDnsNames().Concat(x.EnumerateIPAddresses().Select(i => i.ToString()))).Distinct());
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            report.Error = Tr.T("Timed out", "انتهت المهلة");
        }
        catch (Exception ex)
        {
            report.Error = ex.GetBaseException().Message;
            report.Findings.Add(ExplainFailure(ex, host, port, tcpConnected: report.RemoteIp.Length > 0));
        }

        // Probe versions only when TCP connected: a handshake failure is often a version mismatch, and the table shows it.
        if (probeVersions && report.RemoteIp.Length > 0)
            foreach (var (name, proto) in Versions)
                report.Protocols.Add(await ProbeAsync(host, port, name, proto, timeout, ct).ConfigureAwait(false));

        if (report.Connected) report.Findings.AddRange(Analyze(report, leaf, errors, chainStatus.Distinct().ToList(), DateTime.UtcNow));
        else if (report.Findings.Count == 0) report.Findings.Add(new(Level.Bad, Tr.T("No TLS connection", "لا يوجد اتصال TLS"), report.Error));
        leaf?.Dispose();
        return report;
    }

    static async Task<TlsProtocolResult> ProbeAsync(string host, int port, string name, SslProtocols proto, TimeSpan timeout, CancellationToken ct)
    {
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(timeout);
            using var tcp = new TcpClient();
            await tcp.ConnectAsync(host, port, cts.Token).ConfigureAwait(false);
            await using var ssl = new SslStream(tcp.GetStream(), false);
            await ssl.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
            {
                TargetHost = host,
                EnabledSslProtocols = proto,
                CertificateRevocationCheckMode = X509RevocationMode.NoCheck,
                RemoteCertificateValidationCallback = (_, _, _, _) => true,
            }, cts.Token).ConfigureAwait(false);
            string cipher = "";
            try { cipher = ssl.NegotiatedCipherSuite.ToString(); } catch { }
            return new(name, true, cipher);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return new(name, false, Tr.T("timed out", "انتهت المهلة"));
        }
        catch (Exception ex)
        {
            return new(name, false, ex.GetBaseException().Message);
        }
    }

    public static TlsChainCert Describe(X509Certificate2 c, string status)
    {
        string key = c.GetKeyAlgorithm() switch
        {
            "1.2.840.113549.1.1.1" => $"RSA {c.GetRSAPublicKey()?.KeySize}",
            "1.2.840.10045.2.1" => $"ECDSA {c.GetECDsaPublicKey()?.KeySize}",
            var o => c.PublicKey.Oid.FriendlyName ?? o,
        };
        return new(c.GetNameInfo(X509NameType.SimpleName, false), c.GetNameInfo(X509NameType.SimpleName, true),
            c.NotBefore.ToUniversalTime(), c.NotAfter.ToUniversalTime(), key, c.SignatureAlgorithm.FriendlyName ?? c.SignatureAlgorithm.Value ?? "", c.Thumbprint, status);
    }

    /// <summary>Plain-language reason for a connection or handshake failure.</summary>
    public static TlsFinding ExplainFailure(Exception ex, string host, int port, bool tcpConnected = false)
    {
        var b = ex.GetBaseException();
        // After TCP connected, a reset or close is a handshake failure (Windows reports a reset as IOException -> SocketException).
        if (!tcpConnected && b is SocketException se)
            return se.SocketErrorCode switch
            {
                SocketError.HostNotFound or SocketError.NoData or SocketError.TryAgain => new(Level.Bad, Tr.T("The name does not resolve", "الاسم لا يُحل"),
                    Tr.T($"DNS has no address for {host}. Check the spelling, or use the DNS Lookup tool.", $"لا يوجد عنوان لـ {host} في DNS. راجع الكتابة، أو استخدم أداة استعلام DNS.")),
                SocketError.ConnectionRefused => new(Level.Bad, Tr.T($"Nothing is listening on port {port}", $"لا شيء يستمع على المنفذ {port}"),
                    Tr.T("The server answered but refused the TCP connection. Check the port number and that the service is running.", "الخادم ردّ لكنه رفض اتصال TCP. راجع رقم المنفذ وأن الخدمة تعمل.")),
                SocketError.TimedOut => new(Level.Bad, Tr.T("No reply", "لا يوجد رد"),
                    Tr.T("The connection timed out. A firewall may be dropping traffic to this port.", "انتهت مهلة الاتصال. قد يكون جدار ناري يُسقط الاتصال بهذا المنفذ.")),
                _ => new(Level.Bad, Tr.T("Could not connect", "تعذّر الاتصال"), b.Message),
            };
        if (tcpConnected || ex is AuthenticationException || b is AuthenticationException || ex is IOException || b is IOException)
            return new(Level.Bad, Tr.T("The TLS handshake failed", "فشلت مصافحة TLS"),
                Tr.T($"TCP connected, but the TLS handshake did not finish ({b.Message}). Common causes: the port does not speak TLS (for example plain HTTP or SMTP before STARTTLS), "
                     + "the server and this PC share no TLS version or cipher (see the version table), or the server requires a client certificate.",
                     $"تم اتصال TCP لكن مصافحة TLS لم تكتمل ({b.Message}). أسباب شائعة: المنفذ لا يستخدم TLS (مثل HTTP العادي أو SMTP قبل STARTTLS)، "
                     + "أو لا يوجد إصدار TLS أو تشفير مشترك بين الخادم وهذا الجهاز (راجع جدول الإصدارات)، أو الخادم يطلب شهادة عميل."));
        return new(Level.Bad, Tr.T("Could not connect", "تعذّر الاتصال"), b.Message);
    }

    /// <summary>Plain-language explanation and fix for one chain status flag, or null when it needs no finding.</summary>
    public static TlsFinding? ExplainChainStatus(X509ChainStatusFlags f) => f switch
    {
        X509ChainStatusFlags.NotTimeValid => new(Level.Bad, Tr.T("A certificate is expired or not yet valid", "شهادة منتهية أو لم يبدأ سريانها"),
            Tr.T("Renew the certificate on the server (or check the server and PC clocks). Browsers show NET::ERR_CERT_DATE_INVALID.", "جدّد الشهادة على الخادم (أو راجع ساعة الخادم والجهاز). المتصفحات تعرض NET::ERR_CERT_DATE_INVALID.")),
        X509ChainStatusFlags.UntrustedRoot => new(Level.Bad, Tr.T("The root is not trusted", "الجذر غير موثوق"),
            Tr.T("The certificate is self-signed or from a private CA that this PC does not trust. Use a public CA, or install your company root on the clients.", "الشهادة موقّعة ذاتيًا أو من جهة إصدار خاصة لا يثق بها هذا الجهاز. استخدم جهة إصدار عامة، أو ثبّت جذر شركتك على الأجهزة.")),
        X509ChainStatusFlags.PartialChain => new(Level.Bad, Tr.T("The chain is incomplete", "السلسلة ناقصة"),
            Tr.T("An intermediate certificate is missing and could not be found. Install the full chain (leaf + intermediates) on the server.", "توجد شهادة وسيطة ناقصة ولم يُعثر عليها. ثبّت السلسلة كاملة (الشهادة + الوسيطة) على الخادم.")),
        X509ChainStatusFlags.Revoked => new(Level.Bad, Tr.T("A certificate is revoked", "شهادة ملغاة"),
            Tr.T("The CA revoked it. Issue and install a new certificate.", "ألغتها جهة الإصدار. استخرج شهادة جديدة وثبّتها.")),
        X509ChainStatusFlags.NotSignatureValid => new(Level.Bad, Tr.T("A signature in the chain is invalid", "توقيع غير صالح في السلسلة"),
            Tr.T("The chain does not verify. Reinstall the certificate and its intermediate from the CA.", "السلسلة لا تتحقق. أعد تثبيت الشهادة والوسيطة من جهة الإصدار.")),
        X509ChainStatusFlags.NotValidForUsage => new(Level.Bad, Tr.T("The certificate is not valid for TLS servers", "الشهادة غير صالحة لخوادم TLS"),
            Tr.T("Its key usage does not include server authentication. Request a TLS server certificate.", "استخدامات المفتاح لا تشمل مصادقة الخادم. اطلب شهادة خادم TLS.")),
        X509ChainStatusFlags.RevocationStatusUnknown or X509ChainStatusFlags.OfflineRevocation => null, // revocation is not checked here
        X509ChainStatusFlags.NoError => null,
        _ => new(Level.Warn, Tr.T("Chain problem", "مشكلة في السلسلة"), f.ToString()),
    };

    public static List<TlsFinding> Analyze(TlsReport r, X509Certificate2? leaf, SslPolicyErrors errors, IReadOnlyList<X509ChainStatusFlags> chain, DateTime nowUtc)
    {
        var list = new List<TlsFinding>();
        if (leaf == null) { list.Add(new(Level.Bad, Tr.T("No certificate", "لا توجد شهادة"), Tr.T("The server sent no certificate.", "الخادم لم يرسل شهادة."))); return list; }

        if ((errors & SslPolicyErrors.RemoteCertificateNameMismatch) != 0)
            list.Add(new(Level.Bad, Tr.T($"The certificate is not for {r.Host}", $"الشهادة ليست لـ {r.Host}"),
                Tr.T($"It covers: {string.Join(", ", r.Sans.Take(8))}. Browsers show NET::ERR_CERT_COMMON_NAME_INVALID. Add {r.Host} to the certificate's names, or point the name at the right server.",
                     $"الشهادة تغطي: {string.Join(", ", r.Sans.Take(8))}. المتصفحات تعرض NET::ERR_CERT_COMMON_NAME_INVALID. أضف {r.Host} إلى أسماء الشهادة، أو وجّه الاسم إلى الخادم الصحيح.")));
        else list.Add(new(Level.Ok, Tr.T("The name matches", "الاسم مطابق"), Tr.T($"{r.Host} is covered by the certificate.", $"{r.Host} مشمول في الشهادة.")));

        var chainFindings = chain.Select(ExplainChainStatus).OfType<TlsFinding>().DistinctBy(f => f.Title).ToList();
        list.AddRange(chainFindings);
        if (chainFindings.Count == 0) list.Add(new(Level.Ok, Tr.T("The chain is trusted", "السلسلة موثوقة"), Tr.T($"{r.Chain.Count} certificate(s), ending at a root this PC trusts.", $"{r.Chain.Count} شهادة، تنتهي بجذر يثق به هذا الجهاز.")));

        // Windows fetches missing intermediates by itself (AIA), so a chain can look fine here and still fail on Android, Linux or curl.
        bool selfSigned = leaf.SubjectName.RawData.AsSpan().SequenceEqual(leaf.IssuerName.RawData);
        if (r.CertsSentByServer == 1 && !selfSigned)
            list.Add(new(Level.Warn, Tr.T("The server sends only its own certificate", "الخادم يرسل شهادته فقط"),
                Tr.T("No intermediate was sent. Windows can download it, but curl, Java, some Android versions and other clients fail with \"unable to get local issuer certificate\". Configure the full chain file on the server.",
                     "لم تُرسل شهادة وسيطة. ويندوز يستطيع تنزيلها، لكن curl وJava وبعض إصدارات أندرويد وغيرها تفشل بخطأ \"unable to get local issuer certificate\". اضبط ملف السلسلة الكامل على الخادم.")));

        list.Add(ExpiryFinding(leaf.NotAfter.ToUniversalTime(), nowUtc));
        if (KeyFinding(r.Chain.FirstOrDefault()?.Key ?? "") is { } k) list.Add(k);
        if ((r.Chain.FirstOrDefault()?.Signature ?? "").Contains("sha1", StringComparison.OrdinalIgnoreCase))
            list.Add(new(Level.Warn, Tr.T("SHA-1 signature", "توقيع SHA-1"), Tr.T("Modern clients reject SHA-1 certificates. Reissue with SHA-256.", "العملاء الحديثون يرفضون شهادات SHA-1. أعد الإصدار بـ SHA-256.")));
        list.AddRange(ProtocolFindings(r.Protocols));
        return list;
    }

    public static TlsFinding ExpiryFinding(DateTime notAfterUtc, DateTime nowUtc)
    {
        var days = (int)Math.Floor((notAfterUtc - nowUtc).TotalDays);
        if (days < 0) return new(Level.Bad, Tr.T($"Expired {-days} day(s) ago", $"انتهت منذ {-days} يوم"), Tr.T($"Expired on {notAfterUtc:yyyy-MM-dd} (UTC). Renew it.", $"انتهت في {notAfterUtc:yyyy-MM-dd} (UTC). جدّدها."));
        if (days <= 14) return new(Level.Bad, Tr.T($"Expires in {days} day(s)", $"تنتهي خلال {days} يوم"), Tr.T($"Expires on {notAfterUtc:yyyy-MM-dd} (UTC). Renew it now.", $"تنتهي في {notAfterUtc:yyyy-MM-dd} (UTC). جدّدها الآن."));
        if (days <= 30) return new(Level.Warn, Tr.T($"Expires in {days} days", $"تنتهي خلال {days} يومًا"), Tr.T($"Expires on {notAfterUtc:yyyy-MM-dd} (UTC). Plan the renewal.", $"تنتهي في {notAfterUtc:yyyy-MM-dd} (UTC). خطّط للتجديد."));
        return new(Level.Ok, Tr.T($"Valid for {days} more days", $"صالحة لمدة {days} يومًا أخرى"), Tr.T($"Expires on {notAfterUtc:yyyy-MM-dd} (UTC).", $"تنتهي في {notAfterUtc:yyyy-MM-dd} (UTC)."));
    }

    /// <summary>Flags RSA keys under 2048 bits and ECDSA under 256 bits. Input is the Key column, e.g. "RSA 2048".</summary>
    public static TlsFinding? KeyFinding(string key)
    {
        var parts = key.Split(' ');
        if (parts.Length != 2 || !int.TryParse(parts[1], out var bits)) return null;
        bool weak = parts[0] == "RSA" ? bits < 2048 : parts[0] == "ECDSA" && bits < 256;
        return weak ? new(Level.Bad, Tr.T($"Weak key: {key}", $"مفتاح ضعيف: {key}"), Tr.T("Use RSA 2048+ or ECDSA P-256+.", "استخدم RSA 2048 أو أكثر، أو ECDSA P-256 أو أكثر."))
                    : new(Level.Ok, Tr.T($"Key: {key}", $"المفتاح: {key}"), "");
    }

    public static List<TlsFinding> ProtocolFindings(IReadOnlyList<TlsProtocolResult> protocols)
    {
        var list = new List<TlsFinding>();
        if (protocols.Count == 0) return list;
        bool Has(string n) => protocols.Any(p => p.Name == n && p.Supported);
        if (Has("TLS 1.0") || Has("TLS 1.1"))
            list.Add(new(Level.Warn, Tr.T("Old TLS versions are still accepted", "إصدارات TLS قديمة ما زالت مقبولة"),
                Tr.T($"{string.Join(" and ", new[] { "TLS 1.0", "TLS 1.1" }.Where(Has))} are deprecated (RFC 8996). Turn them off on the server unless a legacy client needs them.",
                     $"{string.Join(" و", new[] { "TLS 1.0", "TLS 1.1" }.Where(Has))} إصدارات مُهملة (RFC 8996). أوقفها على الخادم إلا إذا احتاجها عميل قديم.")));
        if (!Has("TLS 1.2") && !Has("TLS 1.3"))
            list.Add(new(Level.Bad, Tr.T("No TLS 1.2 or 1.3 from this PC", "لا يوجد TLS 1.2 أو 1.3 من هذا الجهاز"),
                Tr.T("Neither modern version could be negotiated. Enable TLS 1.2 (and 1.3) on the server.", "تعذّر التفاوض على أي إصدار حديث. فعّل TLS 1.2 (و1.3) على الخادم.")));
        else if (Has("TLS 1.3")) list.Add(new(Level.Ok, Tr.T("TLS 1.3 is supported", "TLS 1.3 مدعوم"), ""));
        else list.Add(new(Level.Info, Tr.T("TLS 1.2 only (no TLS 1.3 from this PC)", "TLS 1.2 فقط (لا يوجد TLS 1.3 من هذا الجهاز)"),
            Tr.T("Fine for compatibility. Note: Windows 10 cannot make TLS 1.3 client connections, so check from Windows 11 before changing the server.", "مقبول للتوافق. ملاحظة: ويندوز 10 لا يدعم اتصالات TLS 1.3 كعميل، فافحص من ويندوز 11 قبل تعديل الخادم.")));
        return list;
    }

    public static string ToText(TlsReport r)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"TLS check: {r.Host}:{r.Port}{(r.RemoteIp.Length > 0 ? $" ({r.RemoteIp})" : "")}");
        if (r.Connected)
            sb.AppendLine($"{Tr.T("Negotiated", "المتفاوض عليه")}: {r.Protocol}, {r.Cipher}{(r.Alpn.Length > 0 ? $", ALPN {r.Alpn}" : "")}, {r.HandshakeMs} ms");
        else sb.AppendLine($"{Tr.T("Error", "خطأ")}: {r.Error}");
        sb.AppendLine();
        foreach (var f in r.Findings) sb.AppendLine($"[{f.Level}] {f.Title}{(f.Detail.Length > 0 ? " - " + f.Detail : "")}");
        if (r.Protocols.Count > 0)
        {
            sb.AppendLine(); sb.AppendLine(Tr.T("Versions:", "الإصدارات:"));
            foreach (var p in r.Protocols) sb.AppendLine($"  {p.Name}: {(p.Supported ? Tr.T("yes", "نعم") : Tr.T("no", "لا"))}{(p.Detail.Length > 0 ? $" ({p.Detail})" : "")}");
        }
        if (r.Chain.Count > 0)
        {
            sb.AppendLine(); sb.AppendLine(Tr.T($"Chain (server sent {r.CertsSentByServer}):", $"السلسلة (أرسل الخادم {r.CertsSentByServer}):"));
            int i = 0;
            foreach (var c in r.Chain) sb.AppendLine($"  {i++}. {c.Subject} <- {c.Issuer} | {c.NotAfterUtc:yyyy-MM-dd} | {c.Key} | {c.Signature} | {c.Status}");
        }
        if (r.Sans.Count > 0) { sb.AppendLine(); sb.AppendLine("SAN: " + string.Join(", ", r.Sans.Take(30))); }
        return sb.ToString();
    }
}
