using NetSecAtlas.Core;
using NetSecAtlas.Ui;
using NetSecAtlasTools.Pages;

namespace NetSecAtlasTools;

/// <summary>The tool list, in navigation order. Ids are stable: they are used by --tool, UI tests and screenshots.</summary>
public static class ToolRegistry
{
    public const string Everyday = "everyday", Network = "network", Admin = "admin", Utils = "utils";

    const string LocalNetwork = "local-network", LocalData = "local-data", LocalOps = "local-ops", LocalFiles = "local-files";

    public static string CategoryName(string key) => key switch
    {
        Everyday => Tr.T("EVERYDAY SECURITY", "الأمان اليومي"),
        Network => Tr.T("NETWORKING", "الشبكات"),
        Admin => Tr.T("ADMIN & EMAIL", "الإدارة والبريد"),
        Utils => Tr.T("UTILITIES", "أدوات مساعدة"),
        LocalNetwork => Tr.T("NETWORK PLANNING", "تخطيط الشبكات"),
        LocalData => Tr.T("DATA & CONFIGURATION", "البيانات والإعدادات"),
        LocalOps => Tr.T("LOGS & OPERATIONS", "السجلات والتشغيل"),
        LocalFiles => Tr.T("FILES & CERTIFICATES", "الملفات والشهادات"),
        _ => key,
    };

    public static List<ToolPage> Create()
    {
        var list = new List<(string cat, ToolPage page)>
        {
            ("", new HomePage()),
            (Everyday, new HealthCheck.HealthCheckPage()),
            (Everyday, new HashChecker.HashCheckerPage()),
            (Everyday, new PasswordCheck.PasswordCheckPage()),
            (Everyday, new WifiCheck.WifiCheckPage()),
            (Everyday, new ReputationPage()),
            (Everyday, new StartupPage()),
            (Everyday, new WifiQrPage()),
            (Network, new NetDoctor.NetDoctorPage()),
            (Network, new PingMonitor.PingMonitorPage()),
            (Network, new DnsBench.DnsBenchPage()),
            (Network, new PortCheck.PortCheckPage()),
            (Network, new SubnetPage()),
            (Network, new VlsmPage()),
            (Network, new RangePage()),
            (Network, new IpConvertPage()),
            (Network, new MacPage()),
            (Network, new RdapPage()),
            (Network, new PublicIpPage()),
            (Network, new TraceroutePage()),
            (Network, new DnsLookupPage()),
            (Network, new IpConflictPage()),
            (Network, new TlsCheckerPage()),
            (Network, new SyslogServerPage()),
            (Admin, new LockoutTracer.LockoutTracerPage()),
            (Admin, new CertExpiry.CertExpiryPage()),
            (Admin, new HeaderAnalyzer.HeaderAnalyzerPage()),
            (Admin, new CertDecodePage()),
            (Admin, new SpfAnalyzerPage()),
            (Admin, new DmarcAnalyzerPage()),
            (Admin, new DkimPage()),
            (Admin, new EventIdPage()),
            (Utils, new EncodingPage()),
            (Utils, new TimestampPage()),
            (Utils, new JwtPage()),
            (Utils, new RegexPage()),
        };
        list.AddRange(OfflineCatalog.Network.Select(t => (LocalNetwork, (ToolPage)new OfflineUtilityPage(t))));
        list.AddRange(OfflineCatalog.Data.Select(t => (LocalData, (ToolPage)new OfflineUtilityPage(t))));
        list.AddRange(OfflineCatalog.Operations.Select(t => (LocalOps, (ToolPage)new OfflineUtilityPage(t))));
        list.AddRange(OfflineCatalog.LocalFiles.Select(t => (LocalFiles, (ToolPage)new OfflineUtilityPage(t))));
        foreach (var (cat, page) in list) page.Category = cat;
        return list.Select(x => x.page).ToList();
    }
}
