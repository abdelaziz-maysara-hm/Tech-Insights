using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace NetSecAtlas.Core;

public sealed record ConflictEvent(DateTime Time, int EventId, string Ip, string Mac, string Vendor);
public sealed record LocalAddress(string Adapter, string Ip, int PrefixLength, string State, string Mac);
public sealed record IpProbe(string Ip, bool OnLink, string? ArpMac, bool PingReply, double? PingMs);

/// <summary>
/// IP address conflict checks. Windows logs an address conflict as Tcpip event 4199 (and 4198) in the System log, and marks a
/// duplicate address with the "Duplicate" DAD state (ipconfig shows "(Duplicate)"). For a free-address check the program asks the
/// LAN who owns the address (ARP), which only works on the local subnet.
/// </summary>
public static partial class IpConflict
{
    public static readonly int[] EventIds = { 4198, 4199 };

    [GeneratedRegex(@"\b(\d{1,3}(?:\.\d{1,3}){3})\b")] private static partial Regex Ipv4Re();
    [GeneratedRegex(@"\b([0-9A-Fa-f]{2}(?:[-:][0-9A-Fa-f]{2}){5}|[0-9A-Fa-f]{12})\b")] private static partial Regex MacRe();

    /// <summary>Reads the IP and hardware address out of a Tcpip 4198/4199 event message (any Windows display language).</summary>
    public static ConflictEvent? ParseEvent(string message, DateTime time, int eventId)
    {
        if (string.IsNullOrWhiteSpace(message)) return null;
        var ip = Ipv4Re().Matches(message).Select(m => m.Groups[1].Value).FirstOrDefault(s => IPAddress.TryParse(s, out _));
        var macRaw = MacRe().Match(message);
        if (ip is null) return null;
        var mac = macRaw.Success ? FormatMac(macRaw.Groups[1].Value) : "";
        return new(time, eventId, ip, mac, mac.Length > 0 ? MacLookup.Vendor(mac) ?? "" : "");
    }

    public static string FormatMac(string raw)
    {
        var hex = new string((raw ?? "").Where(Uri.IsHexDigit).ToArray()).ToUpperInvariant();
        if (hex.Length != 12) return raw ?? "";
        return string.Join('-', Enumerable.Range(0, 6).Select(i => hex.Substring(i * 2, 2)));
    }

    public static bool SameSubnet(IPAddress a, IPAddress b, int prefix)
    {
        if (a.AddressFamily != AddressFamily.InterNetwork || b.AddressFamily != AddressFamily.InterNetwork || prefix is < 0 or > 32) return false;
        uint ua = BitConverterBe(a), ub = BitConverterBe(b);
        uint mask = prefix == 0 ? 0u : uint.MaxValue << (32 - prefix);
        return (ua & mask) == (ub & mask);
    }

    static uint BitConverterBe(IPAddress ip) { var b = ip.GetAddressBytes(); return (uint)(b[0] << 24 | b[1] << 16 | b[2] << 8 | b[3]); }

    /// <summary>What one probe means, in plain language.</summary>
    public static (Level Level, string Text) Verdict(IpProbe p, IReadOnlyList<LocalAddress> locals)
    {
        var mine = locals.FirstOrDefault(l => l.Ip == p.Ip);
        if (mine != null)
            return mine.State.Equals("Duplicate", StringComparison.OrdinalIgnoreCase)
                ? (Level.Bad, Tr.T($"{p.Ip} is this PC's address on {mine.Adapter}, and Windows marked it Duplicate: another device is using it.",
                                   $"{p.Ip} هو عنوان هذا الجهاز على {mine.Adapter}، وويندوز علّمه «مكرر»: جهاز آخر يستخدمه."))
                : (Level.Ok, Tr.T($"{p.Ip} is this PC's own address on {mine.Adapter} (state: {mine.State}).", $"{p.Ip} هو عنوان هذا الجهاز نفسه على {mine.Adapter} (الحالة: {mine.State})."));
        if (!p.OnLink)
            return p.PingReply
                ? (Level.Info, Tr.T($"{p.Ip} is not on this PC's local subnet, so its hardware address cannot be seen. Something answered ping ({p.PingMs} ms), so the address is in use.",
                                    $"{p.Ip} ليس على الشبكة المحلية لهذا الجهاز، فلا يمكن رؤية عنوانه الفعلي. جهاز ما رد على ping ({p.PingMs} م.ث)، فالعنوان مستخدم."))
                : (Level.Unknown, Tr.T($"{p.Ip} is not on this PC's local subnet and did not answer ping. From here it is not possible to tell whether it is free.",
                                       $"{p.Ip} ليس على الشبكة المحلية لهذا الجهاز ولم يرد على ping. لا يمكن من هنا معرفة إن كان متاحًا."));
        if (p.ArpMac != null)
        {
            var vendor = MacLookup.Vendor(p.ArpMac);
            return (Level.Warn, Tr.T($"{p.Ip} is in use by the device with hardware address {p.ArpMac}{(vendor != null ? $" ({vendor})" : "")}. Do not give this address to another device.",
                                     $"{p.Ip} مستخدم بواسطة الجهاز صاحب العنوان الفعلي {p.ArpMac}{(vendor != null ? $" ({vendor})" : "")}. لا تعطِ هذا العنوان لجهاز آخر."));
        }
        if (p.PingReply)
            return (Level.Warn, Tr.T($"{p.Ip} answered ping, so it is in use.", $"{p.Ip} رد على ping، فهو مستخدم."));
        return (Level.Ok, Tr.T($"No device answered for {p.Ip} (ARP and ping). It looks free right now, but a device that is switched off may still own it: check the DHCP leases or reservations before you assign it.",
                               $"لم يرد أي جهاز على {p.Ip} (ARP وping). يبدو متاحًا الآن، لكن قد يملكه جهاز مغلق حاليًا: راجع عقود DHCP أو الحجوزات قبل أن تعطيه لجهاز."));
    }
}
