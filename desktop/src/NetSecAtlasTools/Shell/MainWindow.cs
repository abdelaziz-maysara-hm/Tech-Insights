using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NetSecAtlas.Core;
using NetSecAtlas.Ui;

namespace NetSecAtlasTools;

/// <summary>The single window: category navigation on the side, the selected tool on the right, status bar at the bottom.</summary>
public sealed class MainWindow : Window
{
    public static MainWindow? Current { get; private set; }
    public const string RepoUrl = "https://github.com/abdelaziz-maysara-hm/Tech-Insights";

    readonly List<ToolPage> _pages;
    ToolPage _current;
    readonly TextBlock _status = new TextBlock { Margin = new Thickness(12, 6, 12, 6), Foreground = U.Muted, TextTrimming = TextTrimming.CharacterEllipsis }.Aid("status");
    readonly TextBlock _state = new TextBlock { Margin = new Thickness(12, 6, 12, 6), Foreground = U.Line, FontSize = 11, Text = "idle" }.Aid("state");

    public MainWindow()
    {
        Current = this;
        _pages = ToolRegistry.Create();
        Width = 1180; Height = 800; MinWidth = 820; MinHeight = 560;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        FontFamily = new FontFamily("Segoe UI"); FontSize = 14;
        Background = U.Bg;
        this.Aid("main-window");
        try { Icon = BitmapFrame.Create(new Uri("pack://application:,,,/NetSecAtlasTools;component/atlas.png")); } catch { }

        var start = AtlasApp.Arg("--tool")?.ToLowerInvariant();
        if (start is null && AtlasApp.Args.Any(a => !a.StartsWith("--") && File.Exists(a))) start = "hashchecker";
        _current = _pages.FirstOrDefault(p => p.Id == start) ?? _pages[0];
        AllowDrop = true;
        Drop += (_, e) =>
        {
            // Files dropped anywhere outside the hash page open it.
            if (_current.Id != "hashchecker" && e.Data.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
            {
                var hash = _pages.OfType<HashChecker.HashCheckerPage>().First();
                Navigate(hash);
                _ = hash.OpenFileAsync(files[0]);
            }
        };
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control && _toolSearch is not null)
            {
                _toolSearch.Focus();
                _toolSearch.SelectAll();
                e.Handled = true;
            }
        };
        Rebuild();
        Loaded += async (_, _) =>
        {
            _current.Activate();
            if (AtlasApp.ScreenshotPath != null)
            {
                await RunSampleAsync();
                await Task.Delay(TimeSpan.FromSeconds(double.TryParse(AtlasApp.Arg("--delay"), out var d) ? d : 2));
                try { Screenshot.Save(this, AtlasApp.ScreenshotPath); } finally { Application.Current.Shutdown(); }
            }
            else if (AtlasApp.Args.Contains("--demo") && !AtlasApp.Test) await RunSampleAsync();
        };
        Closed += (_, _) => Environment.Exit(0); // stop background monitors (ping) immediately
    }

    public IReadOnlyList<ToolPage> Pages => _pages;

    public void SetStatus(string text) => Dispatcher.Invoke(() => _status.Text = text);
    public void SetState(string text) => Dispatcher.Invoke(() => _state.Text = text);

    public void Navigate(ToolPage page) => Navigate(page, revealInSidebar: true);

    void Navigate(ToolPage page, bool revealInSidebar)
    {
        _current = page;
        ShowCurrent(scrollIntoView: revealInSidebar);
        page.Activate();
    }

    public void Navigate(string id) { var p = _pages.FirstOrDefault(x => x.Id == id); if (p != null) Navigate(p); }

    /// <summary>Runs the current tool's sample: fills example input and runs the main action. Used by "Try a sample", --demo and UI tests.</summary>
    public async Task RunSampleAsync()
    {
        var page = _current;
        SetState("busy");
        try
        {
            await page.RunSampleAsync();
            await Task.Delay(300);
            if (!_state.Text.StartsWith("error")) SetState("done");
        }
        catch (Exception ex) { U.ReportError(ex); }
        if (AtlasApp.ScreenshotDir != null)
        {
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            try { Screenshot.Save(this, Path.Combine(AtlasApp.ScreenshotDir, $"{page.Id}-{Tr.Lang}.png")); } catch (Exception ex) { AtlasApp.Log("screenshot: " + ex.Message); }
        }
    }

    // The sidebar, header and content host are built once and kept. Choosing a tool only swaps the header text and the
    // content, so the sidebar keeps its scroll position (2.2 rebuilt the whole window on every click, which jumped the list to the top).
    ListBox? _nav;
    readonly Border _header = new() { Background = U.Brand, Padding = new Thickness(18, 10, 18, 10) };
    readonly Border _host = new() { Padding = new Thickness(16) };
    bool _syncingNav;
    string _filter = "";
    TextBox? _toolSearch;

    /// <summary>Full rebuild: first show and language switch. Keeps the sidebar's scroll offset.</summary>
    void Rebuild()
    {
        var offset = _nav is null ? 0 : NavScroll()?.VerticalOffset ?? 0;
        FlowDirection = Tr.Ar ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        var root = new DockPanel();

        // Status bar.
        var sg = new DockPanel();
        if (_state.Parent is Panel op) op.Children.Remove(_state);
        if (_status.Parent is Panel os) os.Children.Remove(_status);
        DockPanel.SetDock(_state, Dock.Right);
        sg.Children.Add(_state); sg.Children.Add(_status);
        var footer = new Border { BorderBrush = U.Line, BorderThickness = new Thickness(0, 1, 0, 0), Background = Brushes.White, Child = sg };
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(footer);

        // Navigation.
        var nav = new ListBox { Width = 250, BorderThickness = new Thickness(0), Background = Brushes.White, Padding = new Thickness(0, 6, 0, 6) }.Aid("nav");
        ScrollViewer.SetHorizontalScrollBarVisibility(nav, ScrollBarVisibility.Disabled);
        VirtualizingPanel.SetIsVirtualizing(nav, false); // keep every item in the UI Automation tree
        foreach (var group in _pages.GroupBy(p => p.Category))
        {
            if (group.Key.Length > 0)
                nav.Items.Add(new ListBoxItem { Content = ToolRegistry.CategoryName(group.Key), IsEnabled = false, Focusable = false, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = U.Muted, Margin = new Thickness(8, 10, 0, 2) });
            foreach (var p in group)
                nav.Items.Add(new ListBoxItem { Content = p.PageTitle, Tag = p, Padding = new Thickness(16, 6, 8, 6), Cursor = Cursors.Hand }.Aid("nav-" + p.Id));
        }
        nav.SelectionChanged += (_, _) =>
        {
            if (_syncingNav) return;
            if (nav.SelectedItem is not ListBoxItem { Tag: ToolPage p } || p == _current) return;
            // The list already handles focus and visibility for its own mouse and keyboard selection.
            // Only navigation from outside the list (e.g. home cards) should request a reveal.
            Dispatcher.BeginInvoke(() =>
            {
                if (ReferenceEquals(_nav, nav) && nav.SelectedItem is ListBoxItem { Tag: ToolPage selected }
                    && selected == p && p != _current)
                    Navigate(p, revealInSidebar: false);
            });
        };
        _nav = nav;
        var side = new DockPanel();
        var searchLabel = Tr.T("Find a tool (Ctrl+F)", "ابحث عن أداة (Ctrl+F)");
        var search = U.Input(_filter).Aid("tool-search");
        System.Windows.Automation.AutomationProperties.SetName(search, searchLabel);
        _toolSearch = search;
        var result = U.P("", U.Muted).Aid("tool-search-count");
        var searchPanel = U.Stack(U.P(searchLabel, U.Muted), search, result);
        searchPanel.Margin = new Thickness(10, 8, 10, 0);
        DockPanel.SetDock(searchPanel, Dock.Top);
        side.Children.Add(searchPanel);
        side.Children.Add(nav);

        void Filter(bool resetOffset)
        {
            string[] terms = _filter.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var visibleGroups = new HashSet<string>();
            int matches = 0;
            foreach (var row in nav.Items.OfType<ListBoxItem>())
            {
                if (row.Tag is not ToolPage page) continue;
                var words = $"{page.TitleEn} {page.TitleAr} {page.Id} {page.Slug}";
                bool visible = terms.All(t => words.Contains(t, StringComparison.OrdinalIgnoreCase));
                row.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
                if (visible && page.Category != "")
                {
                    matches++;
                    visibleGroups.Add(ToolRegistry.CategoryName(page.Category));
                }
            }
            foreach (var row in nav.Items.OfType<ListBoxItem>())
                if (row.Tag is null && row.Content is string name)
                    row.Visibility = visibleGroups.Contains(name) ? Visibility.Visible : Visibility.Collapsed;
            result.Text = Tr.T(matches == 1 ? "1 tool" : $"{matches} tools", $"{matches} أداة");
            if (resetOffset) NavScroll()?.ScrollToTop();
        }
        search.TextChanged += (_, _) =>
        {
            _filter = search.Text;
            _syncingNav = true;
            try { Filter(resetOffset: true); } finally { _syncingNav = false; }
        };
        search.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.Escape) return;
            search.Clear();
            e.Handled = true;
        };
        Filter(resetOffset: false);
        var navBorder = new Border { BorderBrush = U.Line, BorderThickness = Tr.Ar ? new Thickness(0) : new Thickness(0, 0, 1, 0), Child = side };
        DockPanel.SetDock(navBorder, Dock.Left);
        root.Children.Add(navBorder);

        // Keep the tool header in the content column: wrapping a tool title or
        // tagline can resize that column's page area, never the sidebar viewport.
        var toolPane = new DockPanel();
        if (_header.Parent is Panel hp) hp.Children.Remove(_header);
        DockPanel.SetDock(_header, Dock.Top);
        toolPane.Children.Add(_header);
        if (_host.Parent is Panel cp) cp.Children.Remove(_host);
        toolPane.Children.Add(_host);
        root.Children.Add(toolPane);
        Content = root;
        ShowCurrent(scrollIntoView: false);
        if (offset > 0) Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => NavScroll()?.ScrollToVerticalOffset(offset));
        if (string.IsNullOrEmpty(_status.Text))
            _status.Text = Tr.T("Ready. No telemetry; nothing leaves this PC unless a tool says so.", "جاهز. لا توجد أي قياسات استخدام؛ لا يخرج شيء من جهازك إلا إذا ذكرت الأداة ذلك.");
    }

    /// <summary>Shows the current tool: header text, content and the sidebar selection. Does not rebuild the sidebar.</summary>
    void ShowCurrent(bool scrollIntoView = true)
    {
        Title = $"{_current.PageTitle} — NetSec Atlas Tools";
        _header.Child = BuildHeader();
        if (_current.Parent is Border oldBorder && oldBorder != _host) oldBorder.Child = null;
        _host.Child = _current;
        if (_nav is null) return;
        var item = _nav.Items.OfType<ListBoxItem>().FirstOrDefault(i => i.Tag == _current);
        _syncingNav = true;
        try { _nav.SelectedItem = item; } finally { _syncingNav = false; }
        // Only scrolls if the item is off screen (for example when a tool is opened from the home page cards).
        if (item is { Visibility: Visibility.Visible } && scrollIntoView) _nav.ScrollIntoView(item);
    }

    ScrollViewer? NavScroll()
    {
        if (_nav is null || VisualTreeHelper.GetChildrenCount(_nav) == 0) return null;
        return VisualTreeHelper.GetChild(_nav, 0) is Border b && b.Child is ScrollViewer sv ? sv : FindScroll(_nav);
    }

    static ScrollViewer? FindScroll(DependencyObject d)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
        {
            var c = VisualTreeHelper.GetChild(d, i);
            if (c is ScrollViewer sv) return sv;
            if (FindScroll(c) is { } found) return found;
        }
        return null;
    }

    UIElement BuildHeader()
    {
        var hg = new Grid();
        hg.ColumnDefinitions.Add(new ColumnDefinition());
        hg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var titles = new StackPanel();
        titles.Children.Add(new TextBlock { Text = _current.PageTitle, FontSize = 21, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White }.Aid("tool-title"));
        titles.Children.Add(new TextBlock { Text = _current.Tagline, Foreground = new SolidColorBrush(Color.FromRgb(0xCF, 0xE3, 0xF2)), TextWrapping = TextWrapping.Wrap });
        hg.Children.Add(titles);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        if (_current.HasSample)
            actions.Children.Add(U.HeaderButton(Tr.T("Try a sample", "جرّب مثالًا"), async () => await RunSampleAsync()).Aid("sample"));
        actions.Children.Add(U.HeaderButton(Tr.T("Website", "الموقع"), () => U.Open(Links.Program())).Aid("website"));
        actions.Children.Add(U.HeaderButton(Tr.Ar ? "English" : "عربي", () =>
        {
            Tr.Ar = !Tr.Ar; new Settings { Lang = Tr.Lang }.Save();
            foreach (var p in _pages.Where(p => p.IsActivated)) p.Rebuild();
            Rebuild();
        }).Aid("lang"));
        actions.Children.Add(U.HeaderButton(Tr.T("About", "حول"), ShowAbout).Aid("about"));
        Grid.SetColumn(actions, 1);
        hg.Children.Add(actions);
        return hg;
    }

    void ShowAbout()
    {
        var v = typeof(MainWindow).Assembly.GetName().Version?.ToString(3);
        var text = Tr.T(
            $"NetSec Atlas Tools {v}\n{_pages.Count - 1} free network and security tools in one program.\nFree and open source (MIT). No telemetry, no ads, no accounts.\n\nWebsite: {Links.Site}\nSource: {RepoUrl}",
            $"NetSec Atlas Tools {v}\n{_pages.Count - 1} أداة مجانية للشبكات والأمان في برنامج واحد.\nمجاني ومفتوح المصدر (MIT). بدون قياسات استخدام أو إعلانات أو حسابات.\n\nالموقع: {Links.Site}\nالمصدر: {RepoUrl}");
        if (AtlasApp.Test) { SetStatus(text.Split('\n')[0]); return; }
        MessageBox.Show(this, text, Tr.T("About", "حول"), MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
