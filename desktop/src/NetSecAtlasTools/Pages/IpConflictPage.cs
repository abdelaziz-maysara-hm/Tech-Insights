using System.Diagnostics.Eventing.Reader;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools.Pages;

/// <summary>
/// IP address conflict checker: Windows' own duplicate-address state for this PC's IPv4 addresses, recent conflict events
/// (Tcpip 4198/4199 in the System log), and "is this address free?" via ARP + ping on the local subnet. Read-only.
/// </summary>
public sealed class IpConflictPage : ToolPage
{
    string _target = "", _output = "";
    int _days = 30;
    List<LocalAddress> _locals = new();
    List<ConflictEvent> _events = new();
    string? _eventError;
    bool _scanned;

    public IpConflictPage() : base("ipconflict", "IP Conflict Checker", "فاحص تعارض عناوين IP",
        "Find out whether another device is using this PC's IP address, see past conflict events, and check if an address is free before you assign it.",
        "اعرف إن كان جهاز آخر يستخدم عنوان IP الخاص بجهازك، واعرض أحداث التعارض السابقة، وافحص إن كان عنوان ما متاحًا قبل أن تعطيه لجهاز.", "ip-conflict-checker") { }

    protected override async Task OnDemoAsync()
    {
        await ScanThisPcAsync();
        var gw = Gateway();
        if (gw != null) { _target = gw; await ProbeAsync(); }
    }

    protected override UIElement BuildBody()
    {
        var target = U.Input(_target, mono: true).Aid("input"); target.Width = 200;
        target.TextChanged += (_, _) => _target = target.Text;
        target.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) _ = ProbeAsync(); };
        var days = U.Input(_days.ToString()); days.Width = 60;
        days.TextChanged += (_, _) => { if (int.TryParse(days.Text, out var d)) _days = Math.Clamp(d, 1, 365); };

        var localRows = _locals.Select(l => new[] { l.Adapter, $"{l.Ip}/{l.PrefixLength}", l.State, l.Mac });
        var eventRows = _events.Select(e => new[] { e.Time.ToString("yyyy-MM-dd HH:mm"), e.EventId.ToString(), e.Ip, e.Mac, e.Vendor });
        var dup = _locals.Any(l => l.State == "Duplicate");

        return U.Scroll(U.Stack(
            U.Card(U.Stack(
                U.H(Tr.T("1. This PC", "١. هذا الجهاز")),
                U.P(Tr.T("Windows checks for a duplicate when an address is assigned, marks it Duplicate if another device answers, and writes a Tcpip event (4199) to the System log. This reads both. Nothing is changed.",
                         "ويندوز يتحقق من التكرار عند تعيين العنوان، ويعلّمه «مكرر» إذا رد جهاز آخر، ويكتب حدث Tcpip (4199) في سجل System. هذه الأداة تقرأ الاثنين. لا يُغيَّر أي شيء."), U.Muted),
                U.Row(new TextBlock { Text = Tr.T("Events from the last (days):", "الأحداث خلال آخر (أيام):"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 8) }, days,
                      U.AsyncBtn(Tr.T("Check this PC", "افحص هذا الجهاز"), ScanThisPcAsync, true).Aid("scan")),
                !_scanned ? new TextBlock() : U.Stack(
                    U.FindingRow(dup ? Level.Bad : Level.Ok,
                        dup ? Tr.T("Windows reports a duplicate address on this PC", "ويندوز يبلغ عن عنوان مكرر على هذا الجهاز")
                            : Tr.T("No duplicate address on this PC right now", "لا يوجد عنوان مكرر على هذا الجهاز الآن"),
                        dup ? Tr.T("Another device has the same IP. If the address is static, pick a free one (section 2). If it came from DHCP, run ipconfig /release then ipconfig /renew, and look for a device with a static IP inside the DHCP range.",
                                   "جهاز آخر لديه نفس العنوان. إن كان العنوان ثابتًا فاختر عنوانًا متاحًا (القسم ٢). وإن جاء من DHCP فنفّذ ipconfig /release ثم ipconfig /renew، وابحث عن جهاز بعنوان ثابت داخل نطاق DHCP.")
                            : ""),
                    U.Table(new[] { Tr.T("Adapter", "الكارت"), Tr.T("IPv4 address", "عنوان IPv4"), Tr.T("State", "الحالة"), Tr.T("This PC's MAC", "MAC هذا الجهاز") }, localRows),
                    U.H(Tr.T("Conflict events", "أحداث التعارض"), 15),
                    _eventError != null ? U.P(_eventError, U.WarnBrush)
                    : _events.Count == 0 ? U.P(Tr.T($"No address-conflict events in the last {_days} days.", $"لا توجد أحداث تعارض عناوين خلال آخر {_days} يومًا."), U.Muted)
                    : U.Table(new[] { Tr.T("Time", "الوقت"), Tr.T("Event", "الحدث"), "IP", Tr.T("Other device's MAC", "MAC الجهاز الآخر"), Tr.T("Vendor", "الشركة") }, eventRows)))),
            U.Card(U.Stack(
                U.H(Tr.T("2. Is this address free?", "٢. هل هذا العنوان متاح؟")),
                U.P(Tr.T("Asks the local network who owns the address (ARP), then pings it. Only works for addresses on this PC's own subnet. Use it before you give a printer, camera or server a static IP.",
                         "يسأل الشبكة المحلية عن صاحب العنوان (ARP) ثم يرسل ping. يعمل فقط مع العناوين على نفس الشبكة الفرعية لهذا الجهاز. استخدمه قبل أن تعطي طابعة أو كاميرا أو خادمًا عنوانًا ثابتًا."), U.Muted),
                U.Row(target, U.AsyncBtn(Tr.T("Check address", "افحص العنوان"), ProbeAsync, true).Aid("run"),
                      U.Btn(Tr.T("Copy result", "نسخ النتيجة"), () => U.Copy(_output)).Aid("copy")),
                U.Output(_output, 150)))));
    }

    static string? Gateway() =>
        NetworkInterface.GetAllNetworkInterfaces().Where(n => n.OperationalStatus == OperationalStatus.Up)
            .SelectMany(n => n.GetIPProperties().GatewayAddresses).Select(g => g.Address)
            .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && !a.Equals(IPAddress.Any))?.ToString();

    static List<LocalAddress> ReadLocals()
    {
        var list = new List<LocalAddress>();
        foreach (var n in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (n.NetworkInterfaceType == NetworkInterfaceType.Loopback || n.OperationalStatus != OperationalStatus.Up) continue;
            var mac = IpConflict.FormatMac(n.GetPhysicalAddress().ToString());
            foreach (var a in n.GetIPProperties().UnicastAddresses.Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork))
            {
                string state;
                try { state = a.DuplicateAddressDetectionState.ToString(); } catch { state = "?"; }
                list.Add(new LocalAddress(n.Name, a.Address.ToString(), a.PrefixLength, state, mac));
            }
        }
        return list;
    }

    async Task ScanThisPcAsync()
    {
        SetStatus(Tr.T("Reading adapters and the System log…", "قراءة الكروت وسجل System…"));
        var days = _days;
        (_locals, _events, _eventError) = await Task.Run(() =>
        {
            var locals = ReadLocals();
            var events = new List<ConflictEvent>();
            string? err = null;
            try
            {
                var ms = (long)TimeSpan.FromDays(days).TotalMilliseconds;
                var q = new EventLogQuery("System", PathType.LogName,
                    $"*[System[Provider[@Name='Tcpip'] and (EventID=4198 or EventID=4199) and TimeCreated[timediff(@SystemTime) <= {ms}]]]") { ReverseDirection = true };
                using var reader = new EventLogReader(q);
                for (var rec = reader.ReadEvent(); rec != null && events.Count < 200; rec = reader.ReadEvent())
                    using (rec)
                    {
                        string msg;
                        try { msg = rec.FormatDescription() ?? ""; } catch { msg = ""; }
                        if (msg.Length == 0) msg = string.Join(" ", rec.Properties.Select(p => p.Value is byte[] b ? Convert.ToHexString(b) : p.Value?.ToString()));
                        if (IpConflict.ParseEvent(msg, rec.TimeCreated ?? DateTime.MinValue, rec.Id) is { } e) events.Add(e);
                    }
            }
            catch (Exception ex) { err = Tr.T("Could not read the System log: ", "تعذّرت قراءة سجل System: ") + ex.GetBaseException().Message; }
            return (locals, events, err);
        });
        _scanned = true;
        var dupCount = _locals.Count(l => l.State == "Duplicate");
        _output = string.Join(Environment.NewLine,
            _locals.Select(l => $"{l.Adapter}: {l.Ip}/{l.PrefixLength} {l.State}")
            .Concat(_events.Select(e => $"{e.Time:yyyy-MM-dd HH:mm} {e.EventId} {e.Ip} {e.Mac} {e.Vendor}".TrimEnd())));
        SetStatus(Tr.T($"{_locals.Count} IPv4 address(es), {dupCount} duplicate, {_events.Count} conflict event(s) in {_days} days.",
                       $"{_locals.Count} عنوان IPv4، منها {dupCount} مكرر، و{_events.Count} حدث تعارض خلال {_days} يومًا."));
        Rebuild();
    }

    [DllImport("iphlpapi.dll", ExactSpelling = true)]
    static extern int SendARP(uint destIp, uint srcIp, byte[] macAddr, ref uint physAddrLen);

    async Task ProbeAsync()
    {
        if (!IPAddress.TryParse(_target.Trim(), out var ip) || ip.AddressFamily != AddressFamily.InterNetwork)
        {
            _output = Tr.T("Enter an IPv4 address, for example 192.168.1.50.", "أدخل عنوان IPv4، مثل 192.168.1.50.");
            SetStatus(_output); Rebuild(); return;
        }
        if (!_scanned) _locals = ReadLocals();
        var onLink = _locals.Any(l => IPAddress.TryParse(l.Ip, out var mine) && IpConflict.SameSubnet(mine, ip, l.PrefixLength));
        SetStatus(Tr.T($"Checking {ip}…", $"جارٍ فحص {ip}…"));
        string? mac = null;
        if (onLink)
        {
            mac = await Task.Run(() =>
            {
                var buf = new byte[6]; uint len = 6;
                var rc = SendARP(BitConverter.ToUInt32(ip.GetAddressBytes(), 0), 0, buf, ref len);
                return rc == 0 && len == 6 ? IpConflict.FormatMac(Convert.ToHexString(buf)) : null;
            });
        }
        bool ping = false; double? ms = null;
        try
        {
            using var p = new Ping();
            var r = await p.SendPingAsync(ip, 1500);
            if (r.Status == IPStatus.Success) { ping = true; ms = r.RoundtripTime; }
        }
        catch { }
        var (level, text) = IpConflict.Verdict(new IpProbe(ip.ToString(), onLink, mac, ping, ms), _locals);
        _output = $"[{U.LevelText(level)}] {text}" + Environment.NewLine +
                  $"ARP: {(onLink ? mac ?? Tr.T("no reply", "لا رد") : Tr.T("not on this subnet", "ليس على هذه الشبكة الفرعية"))} · ping: {(ping ? $"{ms} ms" : Tr.T("no reply", "لا رد"))}";
        SetStatus(Tr.T("Done.", "تم."));
        Rebuild();
    }
}
