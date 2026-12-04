using System.Collections.ObjectModel;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools.Pages;

/// <summary>Syslog Server: receive syslog from routers, firewalls and servers on UDP/TCP, filter, export. Also sends test messages.</summary>
public sealed class SyslogServerPage : ToolPage
{
    readonly SyslogServer _server = new();
    readonly List<SyslogMessage> _all = new();
    readonly ObservableCollection<string[]> _rows = new();
    const int MaxRows = 5000;
    int _port = 514, _bind = 1, _minSeverity = 7; // bind 0 = this PC only (127.0.0.1), 1 = all interfaces
    bool _udp = true, _tcp;
    string _filter = "", _sendHost = "127.0.0.1", _sendText = "Test message from NetSec Atlas Tools";
    int _sendSeverity = 6;
    bool _sendTcp;

    public SyslogServerPage() : base("syslogserver", "Syslog Server", "خادم Syslog",
        "Free syslog server for Windows: receive messages from routers, firewalls and servers on UDP or TCP, filter by severity, export to CSV, and send test messages.",
        "خادم Syslog مجاني لويندوز: استقبل رسائل الراوترات والجدران النارية والخوادم عبر UDP أو TCP، وصفِّها حسب الخطورة، وصدّرها CSV، وأرسل رسائل اختبار.", "syslog-server")
    {
        _server.Received += m => Dispatcher.BeginInvoke(() => Add(m));
        _server.Error += e => Dispatcher.BeginInvoke(() => SetStatus(e));
    }

    protected override async Task OnDemoAsync()
    {
        // Sample: listen on this PC only (no firewall prompt) on port 5514, then send three messages to it over UDP and TCP.
        await _server.StopAsync();
        _port = 5514; _bind = 0; _udp = true; _tcp = true; _sendHost = "127.0.0.1";
        Start();
        if (!_server.Running) throw new InvalidOperationException(Tr.T("Could not start the sample listener on port 5514.", "تعذّر بدء المستمع التجريبي على المنفذ 5514."));
        var host = Environment.MachineName;
        var before = _all.Count;
        await Syslog.SendAsync("127.0.0.1", _port, Syslog.Build3164(4, 4, host, "sshd", "Failed password for invalid user admin from 192.0.2.10 port 52114 ssh2", DateTime.Now), tcp: false);
        await Syslog.SendAsync("127.0.0.1", _port, Syslog.Build5424(16, 3, host, "firewall", "", "DROP", "Blocked inbound TCP 203.0.113.9:445", DateTimeOffset.Now), tcp: true);
        await Syslog.SendAsync("127.0.0.1", _port, Syslog.Build3164(16, 6, host, "atlas", "Sample finished", DateTime.Now), tcp: false);
        for (int i = 0; i < 30 && _all.Count < before + 3; i++) await Task.Delay(100);
        Rebuild();
    }

    void Add(SyslogMessage m)
    {
        _all.Add(m);
        if (_all.Count > MaxRows) _all.RemoveAt(0);
        if (Matches(m))
        {
            _rows.Insert(0, Row(m));
            if (_rows.Count > MaxRows) _rows.RemoveAt(_rows.Count - 1);
        }
        SetStatus(Tr.T($"Listening on {(_bind == 0 ? "127.0.0.1" : Tr.T("all interfaces", "كل الواجهات"))} port {_server.Port}. Messages received: {_server.Count}.",
                       $"يستمع على {(_bind == 0 ? "127.0.0.1" : "كل الواجهات")} منفذ {_server.Port}. الرسائل المستلمة: {_server.Count}."));
    }

    bool Matches(SyslogMessage m) => (m.Severity ?? 7) <= _minSeverity &&
        (_filter.Length == 0 || m.Raw.Contains(_filter, StringComparison.OrdinalIgnoreCase) || m.Source.Contains(_filter, StringComparison.OrdinalIgnoreCase));

    static string[] Row(SyslogMessage m) => new[] { m.Received.ToString("HH:mm:ss"), m.Source, m.Transport, m.SeverityName, m.FacilityName, m.Host, m.App, m.Message };

    void Refill()
    {
        _rows.Clear();
        foreach (var m in Enumerable.Reverse(_all).Where(Matches)) _rows.Add(Row(m));
    }

    void Start()
    {
        try
        {
            if (_port is < 1 or > 65535) throw new ArgumentException(Tr.T("The port must be 1-65535.", "المنفذ يجب أن يكون بين 1 و65535."));
            _server.Start(_bind == 0 ? IPAddress.Loopback : IPAddress.Any, _port, _udp, _tcp);
            SetStatus(Tr.T($"Listening on {(_bind == 0 ? "127.0.0.1" : "all interfaces")} port {_server.Port} ({(_udp ? "UDP" : "")}{(_udp && _tcp ? " + " : "")}{(_tcp ? "TCP" : "")}). Point your devices at this PC's IP address.",
                           $"يستمع على {(_bind == 0 ? "127.0.0.1" : "كل الواجهات")} منفذ {_server.Port} ({(_udp ? "UDP" : "")}{(_udp && _tcp ? " + " : "")}{(_tcp ? "TCP" : "")}). وجّه أجهزتك إلى عنوان IP لهذا الجهاز."));
        }
        catch (System.Net.Sockets.SocketException ex) when (ex.SocketErrorCode == System.Net.Sockets.SocketError.AddressAlreadyInUse)
        {
            SetStatus(Tr.T($"Port {_port} is already in use by another program. Stop it or choose another port (devices can usually send to any port).",
                           $"المنفذ {_port} مستخدم من برنامج آخر. أوقفه أو اختر منفذًا آخر (الأجهزة غالبًا تستطيع الإرسال لأي منفذ)."));
        }
        catch (Exception ex) { SetStatus(ex.GetBaseException().Message); }
        Rebuild();
    }

    async Task StopAsync()
    {
        await _server.StopAsync();
        SetStatus(Tr.T($"Stopped. {_all.Count} message(s) kept in the list.", $"توقف. {_all.Count} رسالة محفوظة في القائمة."));
        Rebuild();
    }

    protected override UIElement BuildBody()
    {
        bool on = _server.Running;
        var port = U.Input(_port.ToString(), mono: true).Aid("port"); port.Width = 80; port.IsEnabled = !on;
        port.TextChanged += (_, _) => { if (int.TryParse(port.Text, out var p)) _port = p; };
        var bind = new ComboBox { Width = 230, Margin = new Thickness(0, 0, 8, 8), IsEnabled = !on, SelectedIndex = _bind }.Aid("bind");
        bind.Items.Add(Tr.T("This PC only (127.0.0.1)", "هذا الجهاز فقط (127.0.0.1)")); bind.Items.Add(Tr.T("All network interfaces", "كل واجهات الشبكة"));
        bind.SelectionChanged += (_, _) => _bind = Math.Max(0, bind.SelectedIndex);
        var udp = new CheckBox { Content = "UDP", IsChecked = _udp, IsEnabled = !on, Margin = new Thickness(0, 6, 12, 8) }.Aid("udp");
        udp.Click += (_, _) => _udp = udp.IsChecked == true;
        var tcp = new CheckBox { Content = "TCP", IsChecked = _tcp, IsEnabled = !on, Margin = new Thickness(0, 6, 12, 8) }.Aid("tcp");
        tcp.Click += (_, _) => _tcp = tcp.IsChecked == true;

        var sev = new ComboBox { Width = 170, Margin = new Thickness(0, 0, 8, 8), SelectedIndex = _minSeverity }.Aid("severity");
        foreach (var (n, i) in Syslog.SeverityNames.Select((n, i) => (n, i))) sev.Items.Add(i == 7 ? Tr.T("All severities", "كل المستويات") : Tr.T($"{n} and worse", $"{n} وأخطر"));
        sev.SelectionChanged += (_, _) => { _minSeverity = Math.Max(0, sev.SelectedIndex); Refill(); };
        var filter = U.Input(_filter).Aid("filter"); filter.Width = 200;
        filter.TextChanged += (_, _) => { _filter = filter.Text; Refill(); };

        var grid = U.Table(new[] { Tr.T("Time", "الوقت"), Tr.T("From", "من"), "", Tr.T("Severity", "الخطورة"), Tr.T("Facility", "المصدر"), Tr.T("Host", "المضيف"), Tr.T("App", "التطبيق"), Tr.T("Message", "الرسالة") },
            Array.Empty<string[]>(), 330).Aid("messages");
        grid.ItemsSource = _rows;

        var sendHost = U.Input(_sendHost, mono: true).Aid("send-host"); sendHost.Width = 170;
        sendHost.TextChanged += (_, _) => _sendHost = sendHost.Text;
        var sendText = U.Input(_sendText).Aid("send-text"); sendText.Width = 320;
        sendText.TextChanged += (_, _) => _sendText = sendText.Text;
        var sendSev = new ComboBox { Width = 110, Margin = new Thickness(0, 0, 8, 8), ItemsSource = Syslog.SeverityNames, SelectedIndex = _sendSeverity };
        sendSev.SelectionChanged += (_, _) => _sendSeverity = Math.Max(0, sendSev.SelectedIndex);
        var sendTcp = new CheckBox { Content = "TCP", IsChecked = _sendTcp, Margin = new Thickness(0, 6, 12, 8) };
        sendTcp.Click += (_, _) => _sendTcp = sendTcp.IsChecked == true;

        return U.Scroll(U.Stack(
            U.Card(U.Stack(
                U.P(Tr.T("Receives syslog on this PC. Choose \"All network interfaces\" to get messages from other devices; Windows Firewall may ask once to allow it. The standard port is 514 (UDP). Nothing is sent anywhere; messages stay in memory until you export them.",
                         "يستقبل Syslog على هذا الجهاز. اختر «كل واجهات الشبكة» لاستقبال رسائل الأجهزة الأخرى؛ قد يطلب جدار حماية ويندوز السماح مرة واحدة. المنفذ القياسي 514 (UDP). لا يُرسل شيء لأي مكان؛ الرسائل تبقى في الذاكرة حتى تصدّرها."), U.Muted),
                U.Row(new TextBlock { Text = Tr.T("Port", "المنفذ"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 8) }, port, bind, udp, tcp),
                U.Row(on ? U.AsyncBtn(Tr.T("Stop", "إيقاف"), StopAsync, true).Aid("stop") : U.Btn(Tr.T("Start listening", "ابدأ الاستماع"), Start, true).Aid("start"),
                      U.Btn(Tr.T("Clear", "مسح"), () => { _all.Clear(); _rows.Clear(); }).Aid("clear"),
                      U.Btn(Tr.T("Export CSV…", "تصدير CSV…"), () => U.SaveText(this, Syslog.ToCsv(_all.Where(Matches)), $"syslog-{DateTime.Now:yyyyMMdd-HHmm}.csv", "CSV (*.csv)|*.csv"))))),
            U.Card(U.Stack(U.H(Tr.T("Messages (newest first)", "الرسائل (الأحدث أولًا)")),
                U.Row(sev, filter), grid)),
            U.Card(U.Stack(U.H(Tr.T("Send a test message", "أرسل رسالة اختبار")),
                U.P(Tr.T("Check that a syslog server (this one or another on your network) receives messages.", "تأكد أن خادم Syslog (هذا أو آخر على شبكتك) يستقبل الرسائل."), U.Muted),
                U.Row(sendHost, sendSev, sendTcp),
                U.Row(sendText, U.AsyncBtn(Tr.T("Send", "أرسل"), SendAsync).Aid("send"))))));
    }

    async Task SendAsync()
    {
        var host = _sendHost.Trim();
        int port = _port;
        var idx = host.LastIndexOf(':');
        if (idx > 0 && !host.Contains("::") && int.TryParse(host[(idx + 1)..], out var p)) { port = p; host = host[..idx]; }
        var msg = Syslog.Build3164(16, _sendSeverity, Environment.MachineName, "netsecatlas", _sendText, DateTime.Now);
        await Syslog.SendAsync(host, port, msg, _sendTcp);
        SetStatus(Tr.T($"Sent to {host}:{port} over {(_sendTcp ? "TCP" : "UDP")}.", $"أُرسلت إلى {host}:{port} عبر {(_sendTcp ? "TCP" : "UDP")}."));
    }
}
