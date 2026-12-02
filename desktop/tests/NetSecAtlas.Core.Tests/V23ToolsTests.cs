using System.Net;
using System.Text;
using NetSecAtlas.Core;

namespace NetSecAtlas.Core.Tests;

/// <summary>Tests for the 2.3 tools: DNS Lookup, DKIM Record Checker and IP Conflict Checker.</summary>
public class V23ToolsTests
{
    public V23ToolsTests() { Tr.Ar = false; }

    // Builds a DNS response: header + question (example.com) + answers that point back to the question name with 0xC00C.
    static byte[] Response(ushort qtype, int rcode, bool aa, params (ushort type, uint ttl, byte[] rdata)[] answers)
    {
        var ms = new MemoryStream();
        void U16(int v) { ms.WriteByte((byte)(v >> 8)); ms.WriteByte((byte)v); }
        void U32(uint v) { U16((int)(v >> 16)); U16((int)(v & 0xFFFF)); }
        U16(0x1234);
        U16(0x8180 | (aa ? 0x0400 : 0) | rcode);
        U16(1); U16(answers.Length); U16(0); U16(0);
        ms.Write(Name("example.com"));
        U16(qtype); U16(1);
        foreach (var (type, ttl, rdata) in answers)
        {
            U16(0xC00C); U16(type); U16(1); U32(ttl); U16(rdata.Length); ms.Write(rdata);
        }
        return ms.ToArray();
    }

    static byte[] Name(string n)
    {
        var ms = new MemoryStream();
        foreach (var l in n.Split('.')) { ms.WriteByte((byte)l.Length); ms.Write(Encoding.ASCII.GetBytes(l)); }
        ms.WriteByte(0);
        return ms.ToArray();
    }

    [Fact]
    public void DnsParsesAMxTxtCaaAndCompression()
    {
        var mx = new byte[] { 0, 10 }.Concat(new byte[] { 4, (byte)'m', (byte)'a', (byte)'i', (byte)'l', 0xC0, 0x0C }).ToArray();
        var txt = new byte[] { 5 }.Concat(Encoding.ASCII.GetBytes("hello")).Concat(new byte[] { 6 }).Concat(Encoding.ASCII.GetBytes(" world")).ToArray();
        var caa = new byte[] { 0, 5 }.Concat(Encoding.ASCII.GetBytes("issue")).Concat(Encoding.ASCII.GetBytes("letsencrypt.org")).ToArray();
        var msg = Response(1, 0, true,
            (1, 300, new byte[] { 93, 184, 215, 14 }),
            (15, 3600, mx),
            (16, 60, txt),
            (257, 86400, caa));
        var r = DnsLookup.Parse(msg)!.Value;
        Assert.Equal(0, r.Rcode);
        Assert.True(r.Aa);
        Assert.Equal(4, r.Records.Count);
        Assert.Equal("93.184.215.14", r.Records[0].Value);
        Assert.Equal("example.com", r.Records[0].Name);
        Assert.Equal("10 mail.example.com", r.Records[1].Value);
        Assert.Equal("hello world", r.Records[2].Value);
        Assert.Equal("0 issue \"letsencrypt.org\"", r.Records[3].Value);
        Assert.Equal("CAA", r.Records[3].Type);
    }

    [Fact]
    public void DnsParsesSoaAndAaaaAndNxdomain()
    {
        var soa = Name("ns1.example.com").Concat(Name("hostmaster.example.com"))
            .Concat(new byte[] { 0, 0, 0, 7, 0, 0, 14, 16, 0, 0, 3, 132, 0, 9, 58, 128, 0, 0, 1, 44 }).ToArray();
        var v6 = IPAddress.Parse("2606:4700::1111").GetAddressBytes();
        var r = DnsLookup.Parse(Response(6, 0, false, (6, 3600, soa), (28, 300, v6)))!.Value;
        Assert.Contains("serial=7", r.Records[0].Value);
        Assert.Contains("minimum=300", r.Records[0].Value);
        Assert.StartsWith("ns1.example.com hostmaster.example.com", r.Records[0].Value);
        Assert.Equal("2606:4700::1111", r.Records[1].Value);

        var nx = DnsLookup.Parse(Response(1, 3, false))!.Value;
        Assert.Equal(3, nx.Rcode);
        Assert.Empty(nx.Records);
        Assert.Equal("NXDOMAIN", DnsLookup.RcodeName(3));
        var result = new DnsLookupResult("nope.example", "A", "1.1.1.1", 3, false, false, false, 5, Array.Empty<DnsRecord>(), null);
        Assert.Contains("does not exist", string.Join(" ", DnsLookup.Notes(result)));
    }

    [Fact]
    public void DnsReverseNamesAndQueryNames()
    {
        Assert.Equal("8.8.8.8.in-addr.arpa", DnsLookup.ReverseName("8.8.8.8"));
        Assert.Equal("4.3.2.1.in-addr.arpa", DnsLookup.ReverseName("1.2.3.4"));
        Assert.EndsWith(".0.0.0.0.0.0.0.7.4.6.0.6.2.ip6.arpa", DnsLookup.ReverseName("2606:4700::1111"));
        Assert.StartsWith("1.1.1.1.0.0.0.0", DnsLookup.ReverseName("2606:4700::1111"));
        Assert.Null(DnsLookup.ReverseName("example.com"));
        Assert.Equal("4.3.2.1.in-addr.arpa", DnsLookup.QueryName("1.2.3.4", "PTR"));
        Assert.Equal("example.com", DnsLookup.QueryName("https://Example.com/path", "A"));
        Assert.Equal("xn--mgbh0fb.xn--kgbechtv", DnsLookup.QueryName("مثال.إختبار", "A"));
        Assert.Equal(257, DnsLookup.TypeCode("caa"));
        Assert.Equal("HTTPS", DnsLookup.TypeName(65));
    }

    [Fact]
    public void DnsNotesExplainTtlAndCname()
    {
        var recs = new[] { new DnsRecord("www.example.com", "CNAME", 300, "example.com", "answer"), new DnsRecord("example.com", "A", 120, "192.0.2.1", "answer") };
        var r = new DnsLookupResult("www.example.com", "A", "1.1.1.1", 0, false, false, false, 12, recs, null);
        var notes = string.Join("\n", DnsLookup.Notes(r));
        Assert.Contains("alias (CNAME)", notes);
        Assert.Contains("Lowest TTL 120 s", notes);
        Assert.Contains("www.example.com\t300\tCNAME\texample.com", DnsLookup.ToText(new[] { r }));
    }

    [Fact]
    public void DkimReadsRsa2048AndFlagsTesting()
    {
        var r = DkimRecord.Parse(DkimRecord.Sample, "s1._domainkey.example.com");
        Assert.True(r.Ok, r.Error);
        Assert.Equal(2048, r.KeyBits);
        Assert.Equal("rsa", r.KeyType);
        Assert.Contains("RSA 2048-bit key", r.Text);

        var t = DkimRecord.Parse(DkimRecord.Sample + "; t=y");
        Assert.Contains(t.Findings, f => f.Level == Level.Warn && f.Text.Contains("testing"));
    }

    [Fact]
    public void DkimFlagsWeakRevokedSha1AndBadKeys()
    {
        const string k1024 = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQC/O8tyfDEe7DKMrQ6TmhCX31ab99xJTI9XG5AKtYo8CaLddE/nze4iEQLAGjKIY0aCk/QWbqrOpunKWGwWPeF2qsQ1O7poxBppb8E6lvarcrnhh61mcg18tXiTeNNSBmw+NvE1wvFM/4jQzMUuwVewtRayQbt/ue98ioo/vEFPRwIDAQAB";
        var weak = DkimRecord.Parse("v=DKIM1; k=rsa; p=" + k1024);
        Assert.Equal(1024, weak.KeyBits);
        Assert.True(weak.Ok);
        Assert.Contains(weak.Findings, f => f.Level == Level.Warn);

        var revoked = DkimRecord.Parse("v=DKIM1; p=");
        Assert.False(revoked.Ok);
        Assert.Contains("revoked", revoked.Text);

        var sha1 = DkimRecord.Parse("v=DKIM1; h=sha1; p=" + k1024);
        Assert.False(sha1.Ok);
        Assert.Contains("RFC 8301", sha1.Text);

        Assert.False(DkimRecord.Parse("v=DKIM1; p=not-base64!!").Ok);
        Assert.False(DkimRecord.Parse("v=spf1 -all").Ok);
        Assert.False(DkimRecord.Parse("v=DKIM2; p=" + k1024).Ok);

        var ed = DkimRecord.Parse("v=DKIM1; k=ed25519; p=11qYAYKxCrfVS/7TyWQHOg7hcvPapiMlrwIaaPcHURo=");
        Assert.True(ed.Ok, ed.Text);
        Assert.Equal(256, ed.KeyBits);
    }

    [Fact]
    public void DkimSelectorFromSignatureHeaderAndPick()
    {
        var hdr = "DKIM-Signature: v=1; a=rsa-sha256; c=relaxed/relaxed; d=example.com;\r\n s=selector1; t=1764240000; h=from:to:subject;\r\n bh=abc=; b=xyz=";
        var (s, d) = DkimRecord.FromSignatureHeader(hdr);
        Assert.Equal("selector1", s);
        Assert.Equal("example.com", d);
        Assert.Equal("selector1._domainkey.example.com", DkimRecord.QueryName("selector1", "https://example.com/"));
        Assert.Equal("v=DKIM1; p=abc", DkimRecord.PickRecord(new[] { "google-site-verification=x", "v=DKIM1; p=abc" }));
        Assert.Contains("selector1", DkimRecord.CommonSelectors);
    }

    [Fact]
    public void IpConflictParsesEventsAndGivesVerdicts()
    {
        var msg = "The system detected an address conflict for IP address 192.168.1.50 with the system having network hardware address 08-00-27-11-22-33. Network operations on this system may be disrupted as a result.";
        var e = IpConflict.ParseEvent(msg, new DateTime(2026, 12, 1), 4199)!;
        Assert.Equal("192.168.1.50", e.Ip);
        Assert.Equal("08-00-27-11-22-33", e.Mac);
        Assert.Equal("Oracle VirtualBox", e.Vendor);
        Assert.Equal("AA-BB-CC-DD-EE-FF", IpConflict.FormatMac("aabbccddeeff"));

        Assert.True(IpConflict.SameSubnet(IPAddress.Parse("192.168.1.5"), IPAddress.Parse("192.168.1.200"), 24));
        Assert.False(IpConflict.SameSubnet(IPAddress.Parse("192.168.1.5"), IPAddress.Parse("192.168.2.5"), 24));

        var locals = new[] { new LocalAddress("Ethernet", "192.168.1.10", 24, "Duplicate", "00-15-5D-01-02-03") };
        Assert.Equal(Level.Bad, IpConflict.Verdict(new IpProbe("192.168.1.10", true, null, false, null), locals).Level);
        Assert.Equal(Level.Warn, IpConflict.Verdict(new IpProbe("192.168.1.20", true, "08-00-27-11-22-33", true, 1), locals).Level);
        var free = IpConflict.Verdict(new IpProbe("192.168.1.30", true, null, false, null), locals);
        Assert.Equal(Level.Ok, free.Level);
        Assert.Contains("DHCP", free.Text);
        Assert.Equal(Level.Unknown, IpConflict.Verdict(new IpProbe("10.9.9.9", false, null, false, null), locals).Level);
    }
}
