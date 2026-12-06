using System.Globalization;
using NetSecAtlas.Core;

namespace NetSecAtlas.Core.Tests;

public sealed class OfflineExpansionTests
{
    public static IEnumerable<object[]> Cases => OfflineCatalog.All.Select(t => new object[] { t.Id });

    [Fact]
    public void CatalogUsesDistinctBilingualToolIds()
    {
        Assert.Equal(66, OfflineCatalog.All.Count);
        Assert.Equal(OfflineCatalog.All.Count, OfflineCatalog.All.Select(t => t.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(OfflineCatalog.All.Count, OfflineCatalog.All.Select(t => t.TitleEn).Distinct(StringComparer.Ordinal).Count());
        Assert.All(OfflineCatalog.All, t => {
            Assert.Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$", t.Id);
            Assert.Matches("[\u0600-\u06ff]", t.TitleAr);
            Assert.NotEmpty(t.Expected);
        });
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void ExamplesAndInputLimitsAreChecked(string id)
    {
        var tool = OfflineCatalog.All.Single(t => t.Id == id);
        var before = CultureInfo.CurrentCulture;
        try
        {
            foreach (var locale in new[] { "en-US", "ar-EG" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(locale);
                Assert.Contains(tool.Expected, tool.RunExample(), StringComparison.Ordinal);
            }
        }
        finally { CultureInfo.CurrentCulture = before; }
        Assert.Throws<FormatException>(() => tool.Run("  "));
        Assert.Throws<FormatException>(() => tool.Run(new string('x', 1_000_001)));
    }

    [Theory]
    [InlineData("xml-format")]
    [InlineData("dmarc-report-summary")]
    [InlineData("windows-event-xml-summary")]
    public void XmlReadersRejectExternalEntities(string id)
    {
        var tool = OfflineCatalog.All.Single(t => t.Id == id);
        var error = Record.Exception(() => tool.Run("""<!DOCTYPE v [<!ENTITY x SYSTEM "file:///does-not-exist">]><v>&x;</v>"""));
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("file-signature")]
    [InlineData("folder-inventory")]
    public void FileReadersRejectUncPaths(string id)
    {
        var tool = OfflineCatalog.All.Single(t => t.Id == id);
        Assert.Throws<FormatException>(() => tool.Run(@"\\host.example\share\sample"));
    }
}
