using NetSecAtlas.Core;

namespace NetSecAtlas.Core.Tests;

public class MailAuthTests
{
    public MailAuthTests() { Tr.Ar = false; }

    [Fact]
    public void SpfExplainsIncludeIp4AndAll()
    {
        var r = SpfRecord.Parse(SpfRecord.Sample, "example.com");
        Assert.True(r.Ok, r.Error);
        Assert.Equal(1, r.DnsLookups);
        Assert.False(r.TooManyLookups);
        Assert.Contains("v=spf1 include:_spf.google.com ip4:192.0.2.0/24 -all", r.Text);
        Assert.Contains("_spf.google.com", r.Text);
        Assert.Contains("192.0.2.0/24", r.Text);
        Assert.Contains("Fail", r.Text);
        Assert.Contains("does not automatically query include", r.Text);
        Assert.Contains("example.com", r.Text);
        Assert.DoesNotContain("API", r.Text);
    }

    [Fact]
    public void SpfCountsLookupsAndFlagsTheLimit()
    {
        var terms = string.Join(" ", Enumerable.Range(1, 11).Select(i => $"include:spf{i}.example.test"));
        var r = SpfRecord.Parse("v=spf1 " + terms + " -all");
        Assert.True(r.Ok);
        Assert.Equal(11, r.DnsLookups);
        Assert.True(r.TooManyLookups);
        Assert.Contains("limit is 10", r.Text);
    }

    [Fact]
    public void SpfRejectsMissingVersionAndMultipleRecords()
    {
        Assert.False(SpfRecord.Parse("include:example.com -all").Ok);
        var many = SpfRecord.FromTxtRecords(new[] { "v=spf1 -all", "v=spf1 +all", "hello" }, "x.test");
        Assert.False(many.Ok);
        Assert.Contains("PermError", many.Text);
        var none = SpfRecord.FromTxtRecords(new[] { "google-site-verification=abc" });
        Assert.False(none.Ok);
        Assert.Contains("No SPF record", none.Text);
    }

    [Fact]
    public void SpfArabicEditionIsIndependent()
    {
        Tr.Ar = true;
        try
        {
            var r = SpfRecord.Parse(SpfRecord.Sample);
            Assert.True(r.Ok);
            Assert.Contains("فشل", r.Text);
            Assert.Contains("لا تستعلم تلقائيًا", r.Text);
            Assert.DoesNotContain("does not automatically", r.Text);
        }
        finally { Tr.Ar = false; }
    }

    [Fact]
    public void DmarcExplainsRejectAndAlignment()
    {
        var r = DmarcRecord.Parse(DmarcRecord.Sample, "example.com");
        Assert.True(r.Ok, r.Error);
        Assert.Equal("reject", r.Policy);
        Assert.Contains("p=reject", r.Text);
        Assert.Contains("refuse messages that fail DMARC", r.Text);
        Assert.Contains("mailto:dmarc@example.com", r.Text);
        Assert.Contains("Strict DKIM", r.Text);
        Assert.Contains("_dmarc.example.com", r.Text);
    }

    [Fact]
    public void DmarcNotesRfc9989OnPct()
    {
        var r = DmarcRecord.Parse("v=DMARC1; p=none; pct=10");
        Assert.True(r.Ok, r.Error);
        Assert.Contains("RFC 9989", r.Text);
        Assert.Contains("must not be used to ramp policy", r.Text);
    }

    [Fact]
    public void DmarcRequiresPolicyAndSingleRecord()
    {
        Assert.False(DmarcRecord.Parse("v=DMARC1; rua=mailto:x@example.com").Ok);
        var none = DmarcRecord.FromTxtRecords(Array.Empty<string>());
        Assert.False(none.Ok);
        Assert.Contains("No DMARC record", none.Text);
        var many = DmarcRecord.FromTxtRecords(new[] { "v=DMARC1; p=none", "v=DMARC1; p=reject" });
        Assert.False(many.Ok);
        Assert.Contains("More than one DMARC", many.Text);
    }

    [Fact]
    public void DmarcArabicEditionIsIndependent()
    {
        Tr.Ar = true;
        try
        {
            var r = DmarcRecord.Parse(DmarcRecord.Sample);
            Assert.True(r.Ok);
            Assert.Contains("ارفض الرسائل", r.Text);
            Assert.DoesNotContain("refuse messages", r.Text);
        }
        finally { Tr.Ar = false; }
    }

    [Fact]
    public void DnsNameNormalizerStripsUrlAndDot()
    {
        Assert.Equal("example.com", DnsTxt.NormalizeName("https://Example.COM/path"));
        Assert.Equal("example.com", DnsTxt.NormalizeName("example.com."));
        Assert.Equal("", DnsTxt.NormalizeName("   "));
    }

    [Fact]
    public void DnsTxtParserReadsLengthPrefixedStrings()
    {
        // A minimal DNS response: header + question example.com TXT IN + one TXT answer "v=spf1 -all"
        // Built by hand so the test needs no network.
        var q = DnsWire.BuildQuery(0x1234, "example.com", 16);
        // turn it into a response with one TXT answer by appending an answer after the question
        var txt = "v=spf1 -all";
        var rdata = new byte[] { (byte)txt.Length }.Concat(System.Text.Encoding.ASCII.GetBytes(txt)).ToArray();
        var ans = new List<byte>();
        // name pointer to offset 12 (start of question name)
        ans.Add(0xC0); ans.Add(0x0C);
        ans.Add(0x00); ans.Add(16); // type TXT
        ans.Add(0x00); ans.Add(0x01); // class IN
        ans.AddRange(new byte[] { 0, 0, 0, 60 }); // ttl
        ans.Add((byte)(rdata.Length >> 8)); ans.Add((byte)rdata.Length);
        ans.AddRange(rdata);
        var msg = q.ToList();
        msg[2] = 0x81; msg[3] = 0x80; // response, recursion available
        msg[6] = 0; msg[7] = 1; // one answer
        msg.AddRange(ans);
        var records = DnsTxt.ParseTxtAnswers(msg.ToArray());
        Assert.Equal(new[] { "v=spf1 -all" }, records);
    }
}
