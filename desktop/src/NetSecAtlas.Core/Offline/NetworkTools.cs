using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Numerics;

namespace NetSecAtlas.Core;

internal static class NetworkTools
{
    public static IReadOnlyList<OfflineTool> Items { get; } =
    [
        new("ipv6-prefix-plan", "IPv6 Prefix Planner", "مخطط بادئات IPv6",
            "IPv6 CIDR and proposed child prefix length (first and last subnets, no enumeration).",
            "بادئة IPv6 بصيغة CIDR وطول البادئة الفرعية (أول وآخر شبكة دون تعداد).", "2001:db8::/48 64", "65536", Ipv6Plan),
        new("cidr-contains", "CIDR Membership", "التحقق من انتماء عنوان إلى شبكة",
            "One IPv4 or IPv6 CIDR, then one address of the same family.", "شبكة IPv4 أو IPv6 بصيغة CIDR ثم عنوان من النوع نفسه.", "192.0.2.0/24 192.0.2.42", "192.0.2.42 ∈ 192.0.2.0/24", Membership),
        new("cidr-overlap", "Subnet Overlap Check", "فحص تداخل الشبكات الفرعية",
            "Two same-family IPv4 or IPv6 CIDRs.", "شبكتان من النوع نفسه بصيغة CIDR.", "10.0.0.0/24 10.0.0.128/25", "10.0.0.128/25", Overlap),
        new("dns-reverse-name", "Reverse DNS Name Builder", "إنشاء اسم DNS العكسي",
            "One IPv4 or IPv6 address. Converts locally; does not look up DNS.", "عنوان IPv4 أو IPv6 واحد. التحويل محلي من دون استعلام DNS.", "192.0.2.42", "42.2.0.192.in-addr.arpa.", ReverseName),
        new("vlan-normalize", "VLAN List Normalizer", "تنظيم قائمة VLAN",
            "Paste VLAN numbers and ranges (1–4094), separated by commas or spaces.", "ألصق أرقام VLAN ونطاقاتها (1–4094) مفصولة بمسافات أو فواصل.", "10,12,11,102-104,103", "10-12,102-104", VlanNormalize),
        new("vlan-compare", "VLAN Config Comparison", "مقارنة إعدادات VLAN",
            "Two lines: permitted VLANs on side A and side B. Supports ranges.", "سطران: شبكات VLAN المسموح بها على الطرف أ ثم الطرف ب. النطاقات مدعومة.", "10-12,20\n11-12,30", "11-12", VlanCompare),
        new("mtu-payload-budget", "MTU Payload Budget", "حساب الحمولة حسب MTU",
            "Path IP MTU, outer/tunnel overhead, inner IP header and transport header, in bytes.", "قيمة MTU ثم حمل النفق والرأس الداخلي لـIP ورأس النقل، بالبايت.", "1500 50 20 20", "1410 B", Mtu),
        new("file-transfer-time", "Transfer Time Estimate", "تقدير زمن نقل الملفات",
            "File size in GiB, link speed in Mbit/s and usable efficiency as a percentage.", "حجم الملف بـGiB وسرعة الوصلة بـMbit/s والكفاءة الفعلية كنسبة مئوية.", "1 100 80", "107.374182 s", Transfer),
        new("link-utilization", "Link Utilization from Counters", "حساب استخدام الوصلة من العدادات",
            "Two byte counters and elapsed seconds, then the rated link speed in Mbit/s.", "قراءة عداد البايت أولًا وثانيًا ثم المدة بالثواني وسرعة الوصلة بـMbit/s.", "0 12500000 10 100", "10 %", Utilization),
        new("poe-power-budget", "PoE Switch Budget", "ميزانية طاقة PoE",
            "First line: available PoE watts. Next lines: device count and allocated watts per device.", "السطر الأول: القدرة المتاحة بالواط. بعدها سطر لكل مجموعة: العدد والقدرة لكل جهاز.", "120\n4 15.4\n2 30", "-1.6 W", Poe),
        new("ethernet-packet-rate", "Ethernet Packet Rate", "حساب معدل حزم Ethernet",
            "Line speed in Mbit/s and Ethernet frame size in bytes including FCS. Adds 20 bytes for preamble and inter-frame gap.", "سرعة الوصلة بـMbit/s ثم حجم إطار Ethernet بالبايت شاملًا FCS. تُضاف 20 بايت للمقدمة والفاصل.", "1000 64", "1488095.238095 pps", PacketRate),
        new("fiber-optic-budget", "Fiber Optic Link Budget", "ميزانية وصلة الألياف الضوئية",
            "Transmit dBm, receiver sensitivity dBm, length km, dB/km, total connector/splice loss dB, and required reserve dB.", "قدرة الإرسال وحساسية الاستقبال بـdBm، الطول بالكيلومتر، الفقد لكل كم، فقد الوصلات، والهامش المطلوب بـdB.", "-3 -20 10 0.4 3 3", "7 dB", Optics),
        new("dhcp-pool-capacity", "DHCP Pool Capacity", "حساب سعة نطاق DHCP",
            "IPv4 subnet CIDR, first pool address, last pool address, and reserved address count. /31 and /32 are not conventional DHCP pools.", "شبكة IPv4 بصيغة CIDR، ثم أول وآخر عنوان بالنطاق وعدد العناوين المحجوزة. لا يدعم نطاق DHCP المعتاد /31 أو /32.", "192.0.2.0/24 192.0.2.50 192.0.2.99 5", "45", Dhcp),
        new("cidr-aggregate", "CIDR Set Aggregation", "دمج بادئات CIDR",
            "Paste up to 256 IPv4/IPv6 CIDRs separated by spaces, lines or commas. Exact coverage; never adds addresses.", "ألصق حتى 256 بادئة IPv4/IPv6 بمسافات أو أسطر أو فواصل. الدمج لا يضيف عناوين خارج المجموعة.", "10.0.0.0/25\n10.0.0.128/25", "10.0.0.0/24", Aggregate),
        new("dscp-ecn-decode", "DSCP and ECN Decoder", "فك ترميز DSCP وECN",
            "IP traffic class byte (0–255 decimal or 0x00–0xFF hex).", "بايت فئة حركة IP، قيمة عشرية 0–255 أو سداسية 0x00–0xFF.", "0xBA", "DSCP 46 (EF)", TrafficClass),
        new("bandwidth-delay-product", "Bandwidth–Delay Product", "حاصل ضرب عرض النطاق وزمن الوصول",
            "Line rate in Mbit/s and round-trip latency in milliseconds. Estimates bytes in flight.", "سرعة الوصلة بـMbit/s وزمن الذهاب والعودة بالمللي ثانية. يحسب عدد البايتات قيد النقل.", "100 40", "500000 B", Bdp),
        new("route-prefix-choice", "Longest Prefix Route Choice", "تحديد المسار حسب أطول بادئة",
            "First token: destination IP. Remaining tokens: up to 256 candidate routes in CIDR. Models prefix length only, not route metrics.", "أول قيمة: عنوان الوجهة. الباقي حتى 256 مسارًا بصيغة CIDR. يعتمد على طول البادئة فقط دون أوزان المسارات.", "192.0.2.42\n0.0.0.0/0\n192.0.2.0/24\n192.0.2.32/27", "192.0.2.32/27", RouteChoice)
    ];

    private static string L(string en, string ar) => Tr.T(en, ar);
    private static FormatException Invalid(string en, string ar) => new(L(en, ar));
    private static string F(decimal value) => value.ToString("0.######", CultureInfo.InvariantCulture);
    private static string B(BigInteger value) => value.ToString(CultureInfo.InvariantCulture);
    private static string I(int value) => value.ToString(CultureInfo.InvariantCulture);
    private static void Limit(string input)
    {
        if (string.IsNullOrWhiteSpace(input) || input.Length > 8192)
            throw Invalid("Enter 1–8192 characters.", "أدخل من 1 إلى 8192 حرفًا.");
    }
    private static string[] Tokens(string input, bool commas = false)
    {
        Limit(input);
        char[] separators = commas ? [' ', '\t', '\r', '\n', ','] : [' ', '\t', '\r', '\n'];
        return input.Split(separators, StringSplitOptions.RemoveEmptyEntries);
    }
    private static string[] Count(string input, int n)
    {
        var values = Tokens(input);
        if (values.Length != n) throw Invalid($"Enter exactly {n} values.", $"أدخل {n} قيم بالضبط.");
        return values;
    }
    private static decimal D(string value, decimal min, decimal max)
    {
        if (!decimal.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var v) || v < min || v > max)
            throw Invalid("Number outside the allowed range. Use a dot for decimals.", "الرقم خارج النطاق المسموح. استخدم نقطة للكسور العشرية.");
        return v;
    }
    private static int N(string value, int min, int max)
    {
        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var v) || v < min || v > max)
            throw Invalid("Integer outside the allowed range.", "العدد الصحيح خارج النطاق المسموح.");
        return v;
    }
    private static string[] Lines(string input)
    {
        Limit(input);
        var lines = input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length > 129) throw Invalid("At most 129 lines.", "الحد الأقصى 129 سطرًا.");
        return lines;
    }

    private readonly record struct Addr(BigInteger Number, int Bits);
    private readonly record struct Block(BigInteger First, int Bits, int Prefix)
    {
        public BigInteger Size => BigInteger.One << (Bits - Prefix);
        public BigInteger Last => First + Size - 1;
        public string Text => Address(new Addr(First, Bits)) + "/" + I(Prefix);
        public bool Contains(Addr other) => other.Bits == Bits && other.Number >= First && other.Number <= Last;
    }
    private static Addr ParseAddress(string input)
    {
        if (input.Contains('%')) throw Invalid("Zone identifiers are not accepted.", "معرّفات نطاق الواجهة غير مدعومة.");
        if (!input.Contains(':')) return new Addr(Ipv4.Parse(input), 32);
        if (IPAddress.TryParse(input, out var address) && address.AddressFamily == AddressFamily.InterNetworkV6)
            return new Addr(new BigInteger(address.GetAddressBytes(), isUnsigned: true, isBigEndian: true), 128);
        throw Invalid("Invalid IP address.", "عنوان IP غير صالح.");
    }
    private static string Address(Addr ip)
    {
        if (ip.Bits == 32) return Ipv4.Format((uint)ip.Number);
        var octets = ip.Number.ToByteArray(isUnsigned: true, isBigEndian: true);
        var padded = new byte[16];
        octets.CopyTo(padded, 16 - octets.Length);
        return new IPAddress(padded).ToString();
    }
    private static Block Cidr(string input)
    {
        var values = input.Split('/');
        if (values.Length != 2) throw Invalid("Use CIDR notation: address/prefix.", "استخدم صيغة CIDR: عنوان/طول البادئة.");
        var ip = ParseAddress(values[0]);
        var prefix = N(values[1], 0, ip.Bits);
        int hostBits = ip.Bits - prefix;
        return new Block((ip.Number >> hostBits) << hostBits, ip.Bits, prefix);
    }
    private static void SameFamily(int a, int b)
    {
        if (a != b) throw Invalid("Use addresses from the same family.", "استخدم عناوين من النوع نفسه.");
    }
    private static string Ipv6Plan(string input)
    {
        var v = Count(input, 2);
        var parent = Cidr(v[0]);
        if (parent.Bits != 128) throw Invalid("An IPv6 prefix is required.", "يلزم إدخال بادئة IPv6.");
        int prefix = N(v[1], parent.Prefix, 128);
        var child = new Block(parent.First, 128, prefix);
        var last = new Block(parent.Last - child.Size + 1, 128, prefix);
        return $"{L("Parent", "الشبكة الأصلية")}: {parent.Text}\n{L("Child subnets", "عدد الشبكات الفرعية")}: {B(parent.Size / child.Size)}\n{L("Addresses per child", "العناوين لكل شبكة فرعية")}: {B(child.Size)}\n{L("First", "الأولى")}: {child.Text}\n{L("Last", "الأخيرة")}: {last.Text}";
    }
    private static string Membership(string input)
    {
        var v = Count(input, 2);
        var block = Cidr(v[0]);
        var ip = ParseAddress(v[1]);
        SameFamily(block.Bits, ip.Bits);
        return $"{Address(ip)} {(block.Contains(ip) ? "∈" : "∉")} {block.Text}";
    }
    private static string Overlap(string input)
    {
        var v = Count(input, 2);
        var a = Cidr(v[0]);
        var b = Cidr(v[1]);
        SameFamily(a.Bits, b.Bits);
        if (a.Last < b.First || b.Last < a.First)
            return L("The two subnets are disjoint.", "الشبكتان لا تتداخلان.");
        var intersection = a.Prefix >= b.Prefix ? a : b;
        return $"{L("Intersection", "التقاطع")}: {intersection.Text}\n{L("Shared addresses", "العناوين المشتركة")}: {B(intersection.Size)}";
    }
    private static string ReverseName(string input)
    {
        var ip = ParseAddress(Count(input, 1)[0]);
        return ip.Bits == 32
            ? string.Join(".", Address(ip).Split('.').Reverse()) + ".in-addr.arpa."
            : string.Join(".", ip.Number.ToString("x", CultureInfo.InvariantCulture).TrimStart('0').PadLeft(32, '0').Reverse()) + ".ip6.arpa.";
    }

    private static SortedSet<int> VlanSet(string input)
    {
        var entries = Tokens(input, commas: true);
        if (entries.Length is 0 or > 256) throw Invalid("Enter up to 256 VLAN entries.", "أدخل حتى 256 عنصرًا من VLAN.");
        var result = new SortedSet<int>();
        foreach (var token in entries)
        {
            var limits = token.Split('-');
            if (limits.Length > 2) throw Invalid("Invalid VLAN range.", "نطاق VLAN غير صالح.");
            int first = N(limits[0], 1, 4094);
            int last = limits.Length == 1 ? first : N(limits[1], first, 4094);
            for (int n = first; n <= last; n++) result.Add(n);
        }
        return result;
    }
    private static string PrintVlans(IEnumerable<int> source)
    {
        var vlans = source.OrderBy(x => x).ToArray();
        if (vlans.Length == 0) return L("none", "لا يوجد");
        var parts = new List<string>();
        for (int i = 0; i < vlans.Length; i++)
        {
            int start = vlans[i];
            while (i + 1 < vlans.Length && vlans[i + 1] == vlans[i] + 1) i++;
            parts.Add(start == vlans[i] ? I(start) : $"{I(start)}-{I(vlans[i])}");
        }
        return string.Join(",", parts);
    }
    private static string VlanNormalize(string input) => PrintVlans(VlanSet(input));
    private static string VlanCompare(string input)
    {
        var lines = Lines(input);
        if (lines.Length != 2) throw Invalid("Enter two VLAN lists on separate lines.", "أدخل قائمتي VLAN في سطرين منفصلين.");
        var a = VlanSet(lines[0]);
        var b = VlanSet(lines[1]);
        return $"{L("Only A", "الطرف أ فقط")}: {PrintVlans(a.Except(b))}\n{L("Only B", "الطرف ب فقط")}: {PrintVlans(b.Except(a))}\n{L("Both", "مشترك")}: {PrintVlans(a.Intersect(b))}";
    }

    private static string Mtu(string input)
    {
        var v = Count(input, 4);
        int mtu = N(v[0], 68, 65535), outer = N(v[1], 0, 65535), inner = N(v[2], 20, 65535), transport = N(v[3], 0, 65535);
        if (mtu < outer + inner + transport) throw Invalid("Headers exceed the path MTU.", "حجم الرؤوس يتجاوز MTU.");
        return $"{L("Payload", "الحمولة المتاحة")}: {I(mtu - outer - inner - transport)} B";
    }
    private static string Transfer(string input)
    {
        var v = Count(input, 3);
        decimal bytes = D(v[0], .000001m, 1000000m) * 1073741824m;
        decimal rate = D(v[1], .001m, 1000000000m) * 1000000m * D(v[2], .01m, 100m) / 100m;
        return $"{L("Estimated transfer time", "زمن النقل المتوقع")}: {F(bytes * 8 / rate)} s";
    }
    private static string Utilization(string input)
    {
        var v = Count(input, 4);
        decimal lo = D(v[0], 0m, ulong.MaxValue), hi = D(v[1], 0m, ulong.MaxValue);
        if (decimal.Truncate(lo) != lo || decimal.Truncate(hi) != hi || hi < lo)
            throw Invalid("Use increasing whole-byte counters. Counter reset/rollover is not inferred.", "استخدم عدادات بايت صحيحة متزايدة. لا يتم تخمين التفاف العداد أو تصفيره.");
        decimal rate = (hi - lo) * 8 / D(v[2], .001m, 604800m) / 1000000m;
        decimal percent = rate / D(v[3], .001m, 1000000000m) * 100m;
        return $"{L("Observed rate", "السرعة المقاسة")}: {F(rate)} Mbit/s\n{L("Utilization", "نسبة الاستخدام")}: {F(percent)} %";
    }
    private static string Poe(string input)
    {
        var lines = Lines(input);
        if (lines.Length < 2) throw Invalid("Enter a budget and at least one device group.", "أدخل ميزانية ومجموعة أجهزة واحدة على الأقل.");
        decimal budget = D(Count(lines[0], 1)[0], .1m, 100000m), draw = 0;
        foreach (var line in lines.Skip(1))
        {
            var v = Count(line, 2);
            draw += N(v[0], 1, 10000) * D(v[1], .01m, 1000m);
        }
        return $"{L("Allocated", "القدرة المخصصة")}: {F(draw)} W\n{L("Remaining", "المتبقي")}: {F(budget - draw)} W";
    }
    private static string PacketRate(string input)
    {
        var v = Count(input, 2);
        decimal rate = D(v[0], .001m, 1000000000m);
        int frame = N(v[1], 64, 65535);
        return $"{L("Wire packet rate", "معدل الحزم على الوصلة")}: {F(rate * 1000000m / ((frame + 20) * 8m))} pps";
    }
    private static string Optics(string input)
    {
        var v = Count(input, 6);
        decimal tx = D(v[0], -100m, 100m), rx = D(v[1], -100m, 100m);
        decimal km = D(v[2], 0m, 10000m), attenuation = D(v[3], 0m, 100m);
        decimal losses = km * attenuation + D(v[4], 0m, 1000m), reserve = D(v[5], 0m, 1000m);
        decimal estimate = tx - losses;
        return $"{L("Estimated received level", "قدرة الاستقبال المقدرة")}: {F(estimate)} dBm\n{L("Margin after reserve", "الهامش بعد الاحتياطي")}: {F(estimate - rx - reserve)} dB";
    }
    private static string Dhcp(string input)
    {
        var v = Count(input, 4);
        var net = Cidr(v[0]);
        var start = ParseAddress(v[1]);
        var end = ParseAddress(v[2]);
        if (net.Bits != 32 || net.Prefix > 30 || !net.Contains(start) || !net.Contains(end) || start.Number <= net.First || end.Number >= net.Last || end.Number < start.Number)
            throw Invalid("Pool must stay within the IPv4 subnet's host range, in ascending order.", "لازم يكون النطاق داخل عناوين المضيف في شبكة IPv4 وبترتيب تصاعدي.");
        var count = end.Number - start.Number + 1;
        if (!ulong.TryParse(v[3], NumberStyles.None, CultureInfo.InvariantCulture, out var reserved) || reserved > count)
            throw Invalid("Reserved count exceeds the pool size or is invalid.", "العدد المحجوز غير صالح أو يتجاوز حجم النطاق.");
        return $"{L("Pool addresses", "عناوين النطاق")}: {B(count)}\n{L("Available leases", "العناوين القابلة للتأجير")}: {B(count - reserved)}";
    }
    private static string Aggregate(string input)
    {
        var entries = Tokens(input, commas: true);
        if (entries.Length is 0 or > 256) throw Invalid("Enter up to 256 CIDRs.", "أدخل حتى 256 بادئة CIDR.");
        var output = new List<string>();
        foreach (var family in entries.Select(Cidr).GroupBy(b => b.Bits).OrderBy(g => g.Key))
        {
            var spans = family.OrderBy(b => b.First).ToArray();
            var lo = spans[0].First;
            var hi = spans[0].Last;
            foreach (var span in spans.Skip(1))
            {
                if (span.First <= hi + 1) hi = BigInteger.Max(hi, span.Last);
                else
                {
                    AddRange(lo, hi, family.Key, output);
                    lo = span.First;
                    hi = span.Last;
                }
            }
            AddRange(lo, hi, family.Key, output);
        }
        return string.Join("\n", output);
    }
    private static void AddRange(BigInteger lo, BigInteger hi, int bits, List<string> output)
    {
        for (var first = lo; first <= hi;)
        {
            var size = BigInteger.One;
            int hostBits = 0;
            while (hostBits < bits && first % (size << 1) == 0 && first + (size << 1) - 1 <= hi)
            {
                size <<= 1;
                hostBits++;
            }
            output.Add(new Block(first, bits, bits - hostBits).Text);
            first += size;
        }
    }
    private static string TrafficClass(string input)
    {
        string token = Count(input, 1)[0];
        bool hex = token.StartsWith("0x", StringComparison.OrdinalIgnoreCase);
        if (!byte.TryParse(hex ? token[2..] : token, hex ? NumberStyles.AllowHexSpecifier : NumberStyles.None, CultureInfo.InvariantCulture, out var field))
            throw Invalid("Enter one traffic-class byte.", "أدخل بايتًا واحدًا لفئة الحركة.");
        int dscp = field >> 2, ecn = field & 3;
        string label = dscp == 46 ? "EF" : dscp == 44 ? "VA" : dscp % 8 == 0 ? $"CS{I(dscp / 8)}" :
            dscp / 8 is >= 1 and <= 4 && dscp % 8 is 2 or 4 or 6 ? $"AF{I(dscp / 8)}{I(dscp % 8 / 2)}" : L("Other codepoint", "رمز آخر");
        string[] ecnLabels = ["Not-ECT", "ECT(1)", "ECT(0)", "CE"];
        return $"DSCP {I(dscp)} ({label})\nECN {I(ecn)} ({ecnLabels[ecn]})";
    }
    private static string Bdp(string input)
    {
        var v = Count(input, 2);
        decimal bytes = D(v[0], .001m, 1000000000m) * D(v[1], .001m, 600000m) * 125m;
        return $"{L("In-flight data at line rate", "البيانات قيد النقل بسرعة الوصلة")}: {F(bytes)} B";
    }
    private static string RouteChoice(string input)
    {
        var v = Tokens(input, commas: true);
        if (v.Length is < 2 or > 257) throw Invalid("Enter an IP address and 1–256 candidate routes.", "أدخل عنوان IP ومن 1 إلى 256 مسارًا.");
        var destination = ParseAddress(v[0]);
        var options = v.Skip(1).Select(Cidr).Where(b => b.Contains(destination)).OrderByDescending(b => b.Prefix).ToArray();
        if (options.Length == 0) return L("No supplied route matches the destination.", "لا يوجد مسار مطابق للوجهة في القائمة المدخلة.");
        int equal = options.Count(b => options[0].Prefix == b.Prefix);
        return $"{L("Longest matching prefix", "أطول بادئة مطابقة")}: {options[0].Text}\n{L("Equal-prefix entries", "عدد المسارات ذات البادئة نفسها")}: {I(equal)}";
    }
}
