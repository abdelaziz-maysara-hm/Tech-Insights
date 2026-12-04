using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace NetSecAtlas.Core;

public sealed record SecurityEventInfo(int Id, string Log, string En, string Ar, string WhyEn, string WhyAr)
{
    public string Title => Tr.T(En, Ar);
    public string Why => Tr.T(WhyEn, WhyAr);
}

public sealed record EventField(string Name, string Value, string Meaning);

/// <summary>
/// Windows event ID reference (Security, System and PowerShell logs) and a decoder for a pasted event
/// (Event Viewer "Copy details as text" or the XML view): logon types, NTSTATUS codes, Kerberos result codes and ticket encryption types.
/// </summary>
public static partial class SecurityEvents
{
    const string Sec = "Security", Sys = "System", Ps = "PowerShell/Operational";

    public static readonly SecurityEventInfo[] All =
    [
        new(1102, Sec, "The audit log was cleared", "تم مسح سجل التدقيق", "Rare on purpose. Clearing the Security log can hide an intrusion; check who did it.", "نادر عادةً. مسح سجل الأمان قد يخفي اختراقًا؛ تحقّق ممن فعل ذلك."),
        new(4616, Sec, "The system time was changed", "تم تغيير وقت النظام", "Time changes break Kerberos and can confuse log timelines.", "تغيير الوقت يعطّل Kerberos وقد يربك تسلسل السجلات."),
        new(4624, Sec, "An account was successfully logged on", "تم تسجيل دخول حساب بنجاح", "Check the Logon Type and source address: type 10 is RDP, type 3 is network (shares, remote tools).", "راجع نوع الدخول وعنوان المصدر: النوع 10 هو RDP، والنوع 3 دخول شبكي (مجلدات مشتركة وأدوات عن بُعد)."),
        new(4625, Sec, "An account failed to log on", "فشل تسجيل دخول حساب", "Decode Status and Sub Status: wrong password, unknown user, disabled or locked account. Many from one address suggest password guessing.", "فكّ Status وSub Status: كلمة مرور خاطئة أو مستخدم غير موجود أو حساب معطّل أو مقفل. كثرتها من عنوان واحد تعني تخمين كلمات مرور."),
        new(4634, Sec, "An account was logged off", "تم تسجيل خروج حساب", "Pairs with 4624 by Logon ID to measure session length.", "يرتبط بـ 4624 عبر Logon ID لحساب مدة الجلسة."),
        new(4647, Sec, "User initiated logoff", "بدأ المستخدم تسجيل الخروج", "Logged when a user signs out interactively.", "يُسجَّل عند خروج المستخدم بنفسه."),
        new(4648, Sec, "A logon was attempted using explicit credentials", "محاولة دخول باستخدام بيانات اعتماد صريحة", "RunAs, mapped drives with another user, or tools passing credentials. Unexpected ones can mean lateral movement.", "RunAs أو توصيل محرك بحساب آخر أو أدوات تمرر بيانات الاعتماد. غير المتوقع منها قد يعني تنقلًا داخل الشبكة."),
        new(4662, Sec, "An operation was performed on an object", "تم تنفيذ عملية على كائن", "On domain controllers, replication rights used by a non-DC account can indicate DCSync.", "على وحدات التحكم بالنطاق، استخدام صلاحيات النسخ من حساب ليس وحدة تحكم قد يعني DCSync."),
        new(4672, Sec, "Special privileges assigned to new logon", "منح صلاحيات خاصة لجلسة جديدة", "An admin-level logon. Useful to list where admin accounts sign in.", "دخول بمستوى مسؤول. مفيد لمعرفة أين تُستخدم حسابات المسؤول."),
        new(4688, Sec, "A new process has been created", "تم إنشاء عملية جديدة", "Process tracking. Turn on command-line logging to see the full command.", "تتبّع العمليات. فعّل تسجيل سطر الأوامر لرؤية الأمر كاملًا."),
        new(4697, Sec, "A service was installed in the system", "تم تثبيت خدمة في النظام", "New services are a common persistence method. Check the file path.", "الخدمات الجديدة وسيلة شائعة للبقاء على الجهاز. راجع مسار الملف."),
        new(4698, Sec, "A scheduled task was created", "تم إنشاء مهمة مجدولة", "Another common persistence method. Check the action and the account.", "وسيلة شائعة أخرى للبقاء. راجع الإجراء والحساب."),
        new(4699, Sec, "A scheduled task was deleted", "تم حذف مهمة مجدولة", "", ""),
        new(4702, Sec, "A scheduled task was updated", "تم تحديث مهمة مجدولة", "", ""),
        new(4719, Sec, "System audit policy was changed", "تم تغيير سياسة التدقيق", "Turning auditing off can hide later activity.", "إيقاف التدقيق قد يخفي ما يحدث بعده."),
        new(4720, Sec, "A user account was created", "تم إنشاء حساب مستخدم", "", ""),
        new(4722, Sec, "A user account was enabled", "تم تفعيل حساب مستخدم", "", ""),
        new(4723, Sec, "An attempt was made to change an account's password", "محاولة تغيير كلمة مرور حساب", "The user changed their own password.", "المستخدم غيّر كلمة مروره بنفسه."),
        new(4724, Sec, "An attempt was made to reset an account's password", "محاولة إعادة تعيين كلمة مرور حساب", "Someone else (an admin or helpdesk) reset it.", "شخص آخر (مسؤول أو دعم فني) أعاد تعيينها."),
        new(4725, Sec, "A user account was disabled", "تم تعطيل حساب مستخدم", "", ""),
        new(4726, Sec, "A user account was deleted", "تم حذف حساب مستخدم", "", ""),
        new(4728, Sec, "A member was added to a security-enabled global group", "تمت إضافة عضو إلى مجموعة أمان عامة (Global)", "Watch Domain Admins and other privileged groups.", "راقب Domain Admins وغيرها من المجموعات ذات الصلاحيات."),
        new(4729, Sec, "A member was removed from a security-enabled global group", "تمت إزالة عضو من مجموعة أمان عامة (Global)", "", ""),
        new(4732, Sec, "A member was added to a security-enabled local group", "تمت إضافة عضو إلى مجموعة أمان محلية", "Includes the local Administrators group.", "يشمل مجموعة Administrators المحلية."),
        new(4733, Sec, "A member was removed from a security-enabled local group", "تمت إزالة عضو من مجموعة أمان محلية", "", ""),
        new(4738, Sec, "A user account was changed", "تم تغيير حساب مستخدم", "", ""),
        new(4740, Sec, "A user account was locked out", "تم قفل حساب مستخدم", "Caller Computer Name shows where the bad passwords came from. The Lockout Tracer tool finds it for you.", "Caller Computer Name يوضح مصدر كلمات المرور الخاطئة. أداة تتبّع قفل الحسابات تجده لك."),
        new(4756, Sec, "A member was added to a security-enabled universal group", "تمت إضافة عضو إلى مجموعة أمان شاملة (Universal)", "", ""),
        new(4767, Sec, "A user account was unlocked", "تم فتح قفل حساب مستخدم", "", ""),
        new(4768, Sec, "A Kerberos authentication ticket (TGT) was requested", "طلب تذكرة مصادقة Kerberos (TGT)", "Logged on domain controllers. Result Code tells why a request failed.", "يُسجَّل على وحدات التحكم بالنطاق. Result Code يوضح سبب الفشل."),
        new(4769, Sec, "A Kerberos service ticket was requested", "طلب تذكرة خدمة Kerberos", "Many RC4 (0x17) tickets for service accounts from one user can indicate Kerberoasting.", "كثرة تذاكر RC4 (0x17) لحسابات خدمات من مستخدم واحد قد تعني Kerberoasting."),
        new(4770, Sec, "A Kerberos service ticket was renewed", "تم تجديد تذكرة خدمة Kerberos", "", ""),
        new(4771, Sec, "Kerberos pre-authentication failed", "فشل التحقق المسبق في Kerberos", "Failure Code 0x18 is a wrong password. Many in a short time suggest password spraying.", "Failure Code 0x18 يعني كلمة مرور خاطئة. كثرتها في وقت قصير تعني رش كلمات مرور."),
        new(4776, Sec, "The computer attempted to validate the credentials for an account", "حاول الجهاز التحقق من بيانات اعتماد حساب", "NTLM authentication. Error Code uses the same NTSTATUS values as 4625.", "مصادقة NTLM. Error Code يستخدم نفس قيم NTSTATUS في 4625."),
        new(4778, Sec, "A session was reconnected to a Window Station", "تمت إعادة الاتصال بجلسة", "Often an RDP reconnect.", "غالبًا إعادة اتصال RDP."),
        new(4779, Sec, "A session was disconnected from a Window Station", "تم فصل جلسة", "", ""),
        new(4798, Sec, "A user's local group membership was enumerated", "تم استعراض عضوية مستخدم في المجموعات المحلية", "Bursts from unusual processes can be reconnaissance.", "الكثرة من عمليات غير معتادة قد تكون استطلاعًا."),
        new(4799, Sec, "A security-enabled local group membership was enumerated", "تم استعراض أعضاء مجموعة أمان محلية", "", ""),
        new(4800, Sec, "The workstation was locked", "تم قفل الجهاز", "", ""),
        new(4801, Sec, "The workstation was unlocked", "تم فتح قفل الجهاز", "", ""),
        new(4946, Sec, "A rule was added to the Windows Defender Firewall exception list", "تمت إضافة قاعدة إلى استثناءات جدار حماية ويندوز", "", ""),
        new(4947, Sec, "A rule was modified in the Windows Defender Firewall exception list", "تم تعديل قاعدة في استثناءات جدار حماية ويندوز", "", ""),
        new(4948, Sec, "A rule was deleted from the Windows Defender Firewall exception list", "تم حذف قاعدة من استثناءات جدار حماية ويندوز", "", ""),
        new(5136, Sec, "A directory service object was modified", "تم تعديل كائن في الدليل (Active Directory)", "Needs directory service change auditing. Shows the attribute and new value.", "يحتاج تفعيل تدقيق تغييرات الدليل. يوضح الخاصية والقيمة الجديدة."),
        new(5140, Sec, "A network share object was accessed", "تم الوصول إلى مجلد مشترك", "", ""),
        new(5145, Sec, "A network share object was checked to see whether client can be granted desired access", "فحص صلاحية الوصول إلى ملف في مجلد مشترك", "Very noisy; usually filtered.", "كثير جدًا؛ يُصفّى عادةً."),
        new(5156, Sec, "The Windows Filtering Platform has permitted a connection", "سمح Windows Filtering Platform باتصال", "", ""),
        new(5157, Sec, "The Windows Filtering Platform has blocked a connection", "حظر Windows Filtering Platform اتصالًا", "", ""),
        new(41, Sys, "The system has rebooted without cleanly shutting down first (Kernel-Power)", "أُعيد تشغيل النظام دون إيقاف سليم (Kernel-Power)", "Power loss, a crash or a forced power-off.", "انقطاع كهرباء أو انهيار أو إيقاف قسري."),
        new(1074, Sys, "A process or user initiated a restart or shutdown", "عملية أو مستخدم بدأ إعادة تشغيل أو إيقاف", "Shows which program or user asked for the restart, and the reason.", "يوضح أي برنامج أو مستخدم طلب إعادة التشغيل، والسبب."),
        new(6005, Sys, "The Event Log service was started", "بدأت خدمة سجل الأحداث", "Effectively the boot time.", "عمليًا وقت بدء التشغيل."),
        new(6006, Sys, "The Event Log service was stopped", "توقفت خدمة سجل الأحداث", "A clean shutdown.", "إيقاف سليم."),
        new(6008, Sys, "The previous system shutdown was unexpected", "كان الإيقاف السابق غير متوقع", "", ""),
        new(7036, Sys, "A service entered the running or stopped state", "دخلت خدمة حالة التشغيل أو الإيقاف", "", ""),
        new(7045, Sys, "A service was installed in the system", "تم تثبيت خدمة في النظام", "Logged even without Security auditing. Check unknown services and paths in temp folders.", "يُسجَّل حتى بدون تدقيق الأمان. راجع الخدمات غير المعروفة والمسارات داخل مجلدات temp."),
        new(4103, Ps, "PowerShell module logging (pipeline execution)", "تسجيل وحدات PowerShell (تنفيذ الأوامر)", "Needs module logging turned on by policy.", "يحتاج تفعيل تسجيل الوحدات بالسياسة."),
        new(4104, Ps, "PowerShell script block logging", "تسجيل كتل نصوص PowerShell", "Shows the script text that ran, after de-obfuscation. Very useful for investigations.", "يعرض نص السكربت الذي نُفّذ بعد فك التمويه. مفيد جدًا في التحقيقات."),
    ];

    public static readonly Dictionary<int, (string En, string Ar)> LogonTypes = new()
    {
        [0] = ("System (used only by the System account at boot)", "النظام (يستخدمه حساب System عند الإقلاع فقط)"),
        [2] = ("Interactive: at the keyboard", "تفاعلي: من لوحة المفاتيح"),
        [3] = ("Network: shared folder, printer or remote tool", "شبكي: مجلد مشترك أو طابعة أو أداة عن بُعد"),
        [4] = ("Batch: scheduled task", "دفعي: مهمة مجدولة"),
        [5] = ("Service: a service started", "خدمة: بدء تشغيل خدمة"),
        [7] = ("Unlock: the screen was unlocked", "فتح القفل: فُتح قفل الشاشة"),
        [8] = ("NetworkCleartext: password sent in clear text (for example IIS basic auth)", "شبكي بنص واضح: كلمة المرور أُرسلت بدون تشفير (مثل IIS basic auth)"),
        [9] = ("NewCredentials: RunAs /netonly", "بيانات اعتماد جديدة: RunAs /netonly"),
        [10] = ("RemoteInteractive: Remote Desktop (RDP)", "تفاعلي عن بُعد: سطح المكتب البعيد (RDP)"),
        [11] = ("CachedInteractive: cached domain credentials, no DC reached", "تفاعلي مخزّن: بيانات نطاق مخزّنة بدون الوصول لوحدة التحكم"),
        [12] = ("CachedRemoteInteractive: RDP with cached credentials", "تفاعلي عن بُعد مخزّن: RDP ببيانات مخزّنة"),
        [13] = ("CachedUnlock: unlock with cached credentials", "فتح قفل مخزّن: فتح القفل ببيانات مخزّنة"),
    };

    /// <summary>NTSTATUS values seen in 4625 (Status / Sub Status) and 4776 (Error Code).</summary>
    public static readonly Dictionary<uint, (string En, string Ar)> NtStatus = new()
    {
        [0x00000000] = ("Success", "نجاح"),
        [0xC0000064] = ("The user name does not exist", "اسم المستخدم غير موجود"),
        [0xC000006A] = ("The user name is correct but the password is wrong", "اسم المستخدم صحيح لكن كلمة المرور خاطئة"),
        [0xC000006D] = ("Bad user name or password (see Sub Status for the exact reason)", "اسم مستخدم أو كلمة مرور خاطئة (راجع Sub Status للسبب الدقيق)"),
        [0xC000006E] = ("Account restriction (see Sub Status)", "قيد على الحساب (راجع Sub Status)"),
        [0xC000006F] = ("Logon outside the allowed hours", "دخول خارج الساعات المسموح بها"),
        [0xC0000070] = ("Logon from a workstation that is not allowed", "دخول من جهاز غير مسموح به"),
        [0xC0000071] = ("The password has expired", "انتهت صلاحية كلمة المرور"),
        [0xC0000072] = ("The account is disabled", "الحساب معطّل"),
        [0xC000005E] = ("No logon servers available (no domain controller reached)", "لا توجد خوادم دخول متاحة (لم يتم الوصول لوحدة تحكم)"),
        [0xC0000133] = ("The clocks of this PC and the domain controller are too far apart", "فرق كبير بين ساعة الجهاز ووحدة التحكم"),
        [0xC000015B] = ("The user has not been granted this logon type on this computer", "المستخدم غير مسموح له بهذا النوع من الدخول على هذا الجهاز"),
        [0xC0000193] = ("The account has expired", "انتهت صلاحية الحساب"),
        [0xC0000224] = ("The user must change the password at next logon", "يجب على المستخدم تغيير كلمة المرور عند الدخول التالي"),
        [0xC0000234] = ("The account is locked out", "الحساب مقفل"),
        [0xC0000371] = ("The local account store does not contain secret material for this account", "مخزن الحسابات المحلي لا يحتوي بيانات سرية لهذا الحساب"),
        [0xC0000413] = ("Authentication firewall: this account may not authenticate to this machine", "جدار المصادقة: هذا الحساب غير مسموح له بالمصادقة على هذا الجهاز"),
    };

    /// <summary>Kerberos result codes in 4768 / 4769 / 4771 (Result Code, Failure Code or Status).</summary>
    public static readonly Dictionary<uint, (string Name, string En, string Ar)> KerberosCodes = new()
    {
        [0x0] = ("KDC_ERR_NONE", "Success", "نجاح"),
        [0x6] = ("KDC_ERR_C_PRINCIPAL_UNKNOWN", "The user name does not exist in the domain", "اسم المستخدم غير موجود في النطاق"),
        [0x7] = ("KDC_ERR_S_PRINCIPAL_UNKNOWN", "The service (SPN) was not found", "لم يتم العثور على الخدمة (SPN)"),
        [0xC] = ("KDC_ERR_POLICY", "A policy restriction blocked the request (for example logon hours or workstation)", "قيد في السياسة منع الطلب (مثل ساعات الدخول أو الجهاز)"),
        [0xE] = ("KDC_ERR_ETYPE_NOSUPP", "No supported encryption type in common", "لا يوجد نوع تشفير مدعوم مشترك"),
        [0x12] = ("KDC_ERR_CLIENT_REVOKED", "The account is disabled, expired or locked out", "الحساب معطّل أو منتهي أو مقفل"),
        [0x17] = ("KDC_ERR_KEY_EXPIRED", "The password has expired", "انتهت صلاحية كلمة المرور"),
        [0x18] = ("KDC_ERR_PREAUTH_FAILED", "Wrong password", "كلمة مرور خاطئة"),
        [0x19] = ("KDC_ERR_PREAUTH_REQUIRED", "Pre-authentication required (normal first step of many logons)", "التحقق المسبق مطلوب (خطوة أولى طبيعية في كثير من عمليات الدخول)"),
        [0x1F] = ("KRB_AP_ERR_BAD_INTEGRITY", "Integrity check failed (often a key or password mismatch)", "فشل فحص السلامة (غالبًا عدم تطابق المفتاح أو كلمة المرور)"),
        [0x20] = ("KRB_AP_ERR_TKT_EXPIRED", "The ticket has expired", "انتهت صلاحية التذكرة"),
        [0x25] = ("KRB_AP_ERR_SKEW", "The clocks differ by more than 5 minutes", "فرق الساعة أكثر من 5 دقائق"),
    };

    public static readonly Dictionary<uint, (string Name, Level Level)> TicketEncryption = new()
    {
        [0x1] = ("DES-CBC-CRC", Level.Bad),
        [0x3] = ("DES-CBC-MD5", Level.Bad),
        [0x11] = ("AES128-CTS-HMAC-SHA1-96", Level.Ok),
        [0x12] = ("AES256-CTS-HMAC-SHA1-96", Level.Ok),
        [0x17] = ("RC4-HMAC", Level.Warn),
        [0x18] = ("RC4-HMAC-EXP", Level.Bad),
    };

    static readonly int[] KerberosEvents = [4768, 4769, 4770, 4771, 4772, 4773];

    /// <summary>Finds events by number ("4625"), several numbers ("4624 4625") or words ("locked", "قفل"). Empty returns all.</summary>
    public static List<SecurityEventInfo> Search(string query)
    {
        query = (query ?? "").Trim();
        if (query.Length == 0) return All.ToList();
        var ids = NumberRx().Matches(query).Select(m => int.Parse(m.Value, CultureInfo.InvariantCulture)).ToHashSet();
        if (ids.Count > 0 && NumberRx().Replace(query, "").Trim(' ', ',', ';').Length == 0) return All.Where(e => ids.Contains(e.Id)).ToList();
        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return All.Where(e => words.All(w => e.Id.ToString(CultureInfo.InvariantCulture) == w || e.En.Contains(w, StringComparison.OrdinalIgnoreCase)
            || e.Ar.Contains(w, StringComparison.Ordinal) || e.WhyEn.Contains(w, StringComparison.OrdinalIgnoreCase) || e.Log.Contains(w, StringComparison.OrdinalIgnoreCase))).ToList();
    }

    [GeneratedRegex(@"\b\d{1,5}\b")] private static partial Regex NumberRx();
    [GeneratedRegex(@"<EventID[^>]*>\s*(\d+)\s*<|Event ID:\s*(\d+)", RegexOptions.IgnoreCase)] private static partial Regex EventIdRx();
    [GeneratedRegex(@"<Data Name=""(\w+)"">([^<]*)</Data>", RegexOptions.IgnoreCase)] private static partial Regex XmlDataRx();
    [GeneratedRegex(@"^\s*([A-Za-z][A-Za-z ]{2,40}):[ \t]*(\S.*?)\s*$", RegexOptions.Multiline)] private static partial Regex TextFieldRx();

    static uint? Hex(string v)
    {
        v = v.Trim();
        if (v.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && uint.TryParse(v[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var h)) return h;
        return uint.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var d) ? d : null;
    }

    static string Fmt(uint v) => v <= 0xFF ? $"0x{v:X}" : $"0x{v:X8}";

    /// <summary>Decodes a pasted event (text or XML) or a bare event ID. Returns the event ID (if found) and explained fields.</summary>
    public static (int? Id, List<EventField> Fields) Decode(string text)
    {
        text ??= "";
        var fields = new List<EventField>();
        int? id = null;
        var m = EventIdRx().Match(text);
        if (m.Success) id = int.Parse(m.Groups[1].Success && m.Groups[1].Value.Length > 0 ? m.Groups[1].Value : m.Groups[2].Value, CultureInfo.InvariantCulture);
        else if (int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var bare)) id = bare;

        // Collect name/value pairs from XML <Data Name=".."> or "Name: value" text lines; normalise names (no spaces, lower case).
        var pairs = new List<(string Key, string Name, string Value)>();
        foreach (Match d in XmlDataRx().Matches(text)) pairs.Add((d.Groups[1].Value.ToLowerInvariant(), d.Groups[1].Value, d.Groups[2].Value.Trim()));
        if (pairs.Count == 0)
            foreach (Match d in TextFieldRx().Matches(text)) pairs.Add((d.Groups[1].Value.Replace(" ", "").ToLowerInvariant(), d.Groups[1].Value.Trim(), d.Groups[2].Value.Trim()));

        bool kerberos = id is { } k && KerberosEvents.Contains(k);
        foreach (var (key, name, value) in pairs)
        {
            switch (key)
            {
                case "logontype":
                    if (int.TryParse(value, out var lt))
                        fields.Add(new(name, value, LogonTypes.TryGetValue(lt, out var t) ? Tr.T(t.En, t.Ar) : Tr.T("Unknown logon type", "نوع دخول غير معروف")));
                    break;
                case "status" or "substatus" or "failurecode" or "resultcode" or "errorcode":
                    if (Hex(value) is { } code)
                    {
                        string meaning;
                        if ((kerberos || key is "failurecode" or "resultcode") && KerberosCodes.TryGetValue(code, out var kc)) meaning = $"{kc.Name}: {Tr.T(kc.En, kc.Ar)}";
                        else if (NtStatus.TryGetValue(code, out var nt)) meaning = Tr.T(nt.En, nt.Ar);
                        else meaning = Tr.T("Not in the built-in list; search the code in Microsoft docs.", "غير موجود في القائمة المدمجة؛ ابحث عن الرمز في توثيق Microsoft.");
                        fields.Add(new(name, Fmt(code), meaning));
                    }
                    break;
                case "ticketencryptiontype":
                    if (Hex(value) is { } et)
                        fields.Add(new(name, Fmt(et), TicketEncryption.TryGetValue(et, out var e)
                            ? e.Name + (e.Level == Level.Ok ? "" : Tr.T(" (weak: prefer AES; many RC4 service tickets can indicate Kerberoasting)", " (ضعيف: فضّل AES؛ كثرة تذاكر خدمة RC4 قد تعني Kerberoasting)"))
                            : (et == 0xFFFFFFFF ? Tr.T("Request failed (no ticket issued)", "فشل الطلب (لم تُصدر تذكرة)") : Tr.T("Unknown", "غير معروف"))));
                    break;
                case "targetusername" or "accountname" or "subjectusername":
                case "ipaddress" or "sourcenetworkaddress" or "clientaddress":
                case "workstationname" or "callercomputername" or "servicename" or "processname" or "newprocessname" or "commandline":
                    if (value.Length > 0 && value != "-") fields.Add(new(name, value, ""));
                    break;
            }
        }
        return (id, fields.DistinctBy(f => (f.Name, f.Value)).ToList());
    }

    public static string Explain(string text)
    {
        var (id, fields) = Decode(text);
        var sb = new StringBuilder();
        var info = id is { } i ? All.FirstOrDefault(e => e.Id == i) : null;
        if (id == null) sb.AppendLine(Tr.T("No event ID found. Paste an event from Event Viewer (Details > Copy, or the XML view), or type an event ID.",
                                           "لم يُعثر على رقم حدث. الصق حدثًا من عارض الأحداث (التفاصيل > نسخ، أو عرض XML)، أو اكتب رقم الحدث."));
        else if (info == null) sb.AppendLine(Tr.T($"Event {id}: not in the built-in list of {All.Length} security-relevant events.", $"الحدث {id}: غير موجود في القائمة المدمجة ({All.Length} حدثًا مهمًا للأمان)."));
        else
        {
            sb.AppendLine($"{Tr.T("Event", "الحدث")} {info.Id} ({info.Log}): {info.Title}");
            if (info.Why.Length > 0) sb.AppendLine(info.Why);
        }
        if (fields.Count > 0)
        {
            sb.AppendLine();
            foreach (var f in fields) sb.AppendLine($"{f.Name}: {f.Value}{(f.Meaning.Length > 0 ? "  →  " + f.Meaning : "")}");
        }
        return sb.ToString().TrimEnd();
    }
}
