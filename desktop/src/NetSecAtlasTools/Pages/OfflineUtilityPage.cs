using System.Windows;
using System.Windows.Automation;
using Microsoft.Win32;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools.Pages;

internal sealed class OfflineUtilityPage(OfflineTool tool) : ToolPage(tool.Id, tool.TitleEn, tool.TitleAr,
    tool.InputEn, tool.InputAr, tool.Id)
{
    string _input = "", _output = "";
    bool _busy;

    async Task RunAsync(bool example)
    {
        if (_busy) return;
        _busy = true;
        if (example && tool.InputKind == OfflineInput.Text) _input = tool.Sample;
        var input = _input;
        _output = "";
        MainWindow.Current?.SetState("busy");
        try
        {
            _output = await Task.Run(() => example ? tool.RunExample() : tool.Run(input));
            SetStatus(Tr.T("Done. No data left this PC.", "تم. لم تغادر البيانات هذا الجهاز."));
            MainWindow.Current?.SetState("done");
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or IOException or
            UnauthorizedAccessException or InvalidOperationException or OverflowException or
            System.Security.Cryptography.CryptographicException or System.Text.Json.JsonException or System.Xml.XmlException)
        {
            _output = Tr.T("Could not process the input: ", "تعذّرت معالجة المدخل: ") + ex.Message;
            SetStatus(_output);
            MainWindow.Current?.SetState("error: invalid input");
        }
        finally { _busy = false; Rebuild(); }
    }

    protected override Task OnDemoAsync() => RunAsync(example: true);

    void Browse()
    {
        if (tool.InputKind == OfflineInput.File)
        {
            var dialog = new OpenFileDialog { CheckFileExists = true };
            if (dialog.ShowDialog(MainWindow.Current) != true) return;
            _input = dialog.FileName;
        }
        else
        {
            var dialog = new OpenFolderDialog();
            if (dialog.ShowDialog(MainWindow.Current) != true) return;
            _input = dialog.FolderName;
        }
        Rebuild();
    }

    protected override UIElement BuildBody()
    {
        var label = Tr.T(tool.InputEn, tool.InputAr);
        var input = U.Input(_input, multiline: tool.InputKind == OfflineInput.Text,
            height: tool.InputKind == OfflineInput.Text ? 160 : double.NaN, mono: true).Aid("input");
        input.MaxLength = 1_000_000;
        AutomationProperties.SetName(input, label);
        input.TextChanged += (_, _) => _input = input.Text;
        var buttons = U.Row(U.AsyncBtn(Tr.T("Run", "تشغيل"), () => RunAsync(false), true).Aid("run"),
            U.Btn(Tr.T("Copy result", "نسخ النتيجة"), () => U.Copy(_output)));
        if (tool.InputKind != OfflineInput.Text)
            buttons.Children.Insert(0, U.Btn(Tr.T("Browse…", "استعراض…"), Browse).Aid("browse"));
        return U.Scroll(U.Stack(U.Card(U.Stack(U.P(label, U.Muted), input, buttons, U.P(Tr.T("Local only. No uploads.", "تعمل محليًا دون رفع بيانات."), U.Muted))),
            U.Card(U.Stack(U.H(Tr.T("Result", "النتيجة")), U.Output(_output, 230)))));
    }
}
