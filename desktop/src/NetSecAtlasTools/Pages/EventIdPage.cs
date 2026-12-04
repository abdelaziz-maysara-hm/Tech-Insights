using System.Windows;
using System.Windows.Controls;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools.Pages;

/// <summary>Windows Event ID Lookup: reference for security-relevant event IDs and a decoder for a pasted event.</summary>
public sealed class EventIdPage : ToolPage
{
    string _query = "", _event = "", _output = "";

    public const string Sample = """
        Log Name:      Security
        Source:        Microsoft-Windows-Security-Auditing
        Event ID:      4625
        Logon Type:			10
        Account Name:		administrator
        Status:			0xC000006D
        Sub Status:		0xC000006A
        Source Network Address:	203.0.113.25
        """;

    public EventIdPage() : base("eventid", "Windows Event ID Lookup", "دليل أرقام أحداث ويندوز",
        "What Windows security event IDs such as 4624, 4625, 4740 and 4769 mean, and decode a pasted event: logon type, failure reason and Kerberos codes.",
        "ماذا تعني أرقام أحداث الأمان في ويندوز مثل 4624 و4625 و4740 و4769، وفكّ حدث تلصقه: نوع الدخول وسبب الفشل ورموز Kerberos.", "windows-event-id-lookup") { }

    protected override Task OnDemoAsync()
    {
        _event = Sample; _query = "4625";
        Decode();
        return Task.CompletedTask;
    }

    protected override UIElement BuildBody()
    {
        var q = U.Input(_query).Aid("lookup-input"); q.Width = 260;
        q.TextChanged += (_, _) => _query = q.Text;
        q.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) Rebuild(); };
        var ev = U.Input(_event, multiline: true, height: 150, mono: true).Aid("input");
        ev.TextChanged += (_, _) => _event = ev.Text;
        var rows = SecurityEvents.Search(_query).Select(e => new[] { e.Id.ToString(), e.Log, e.Title, e.Why });
        return U.Scroll(U.Stack(
            U.Card(U.Stack(U.H(Tr.T("Decode an event", "فكّ حدث")),
                U.P(Tr.T("In Event Viewer, select the event, open Details and copy it (or the XML view), then paste it here. You can also type just an event ID. Everything is decoded on this PC.",
                         "في عارض الأحداث اختر الحدث وافتح التفاصيل وانسخه (أو عرض XML) والصقه هنا. يمكنك أيضًا كتابة رقم الحدث فقط. كل شيء يُفكّ على هذا الجهاز."), U.Muted),
                ev,
                U.Row(U.Btn(Tr.T("Decode", "فكّ"), Decode, true).Aid("run"), U.Btn(Tr.T("Copy result", "نسخ النتيجة"), () => U.Copy(_output)).Aid("copy")),
                U.Output(_output, 180))),
            U.Card(U.Stack(U.H(Tr.T($"Event ID reference ({SecurityEvents.All.Length} events)", $"مرجع أرقام الأحداث ({SecurityEvents.All.Length} حدثًا)")),
                U.Row(q, U.Btn(Tr.T("Search", "ابحث"), Rebuild).Aid("lookup-run")),
                U.Table(new[] { Tr.T("ID", "الرقم"), Tr.T("Log", "السجل"), Tr.T("Meaning", "المعنى"), Tr.T("Why it matters", "لماذا يهم") }, rows, 320).Aid("lookup-result"),
                U.P(Tr.T("Many Security events only appear when the matching audit policy is on (for example Audit Logon, Audit Kerberos Service Ticket Operations).",
                         "كثير من أحداث الأمان لا تظهر إلا عند تفعيل سياسة التدقيق المناسبة (مثل Audit Logon وAudit Kerberos Service Ticket Operations)."), U.Muted)))));
    }

    void Decode()
    {
        _output = SecurityEvents.Explain(_event);
        var (id, _) = SecurityEvents.Decode(_event);
        if (id is { } i) _query = i.ToString();
        SetStatus(Tr.T("Decoded on this PC.", "تم الفك على هذا الجهاز."));
        Rebuild();
    }
}
