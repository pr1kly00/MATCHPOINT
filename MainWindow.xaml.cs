using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using CommunityToolkit.WinUI.Notifications;

namespace MATCHPOINT;
public partial class MainWindow : Window
{
    private readonly HltvClient _client = new();
    private readonly ObservableCollection<MatchItem> _matches = new();
    private readonly HashSet<string> _following = new();
    private readonly Dictionary<string,string> _known = new();
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(60) };
    private bool _busy;
    public MainWindow()
    {
        InitializeComponent();
        MatchesGrid.ItemsSource = _matches;
        _timer.Tick += async (_,__) => await LoadMatches(false);
        Loaded += async (_,__) => { await LoadMatches(true); _timer.Start(); };
    }
    private async Task LoadMatches(bool first)
    {
        if (_busy) return;
        _busy = true; StatusText.Text = "Connecting to HLTV…";
        try
        {
            var data = await _client.GetMatchesAsync();
            foreach (var m in data)
            {
                if (_known.TryGetValue(m.Id, out var old) && old != m.Score && _following.Contains(m.Id))
                    Notify("Match update", $"{m.DisplayName} — {m.Score}");
                _known[m.Id] = m.Score;
            }
            _matches.Clear();
            foreach (var m in data) _matches.Add(m);
            TotalText.Text = data.Count.ToString();
            ConnectionText.Text = "Connected";
            ConnectionText.Foreground = System.Windows.Media.Brushes.LightGreen;
            StatusText.Text = $"Updated {DateTime.Now:HH:mm:ss} · {data.Count} matches";
            ApplyFilter();
        }
        catch (Exception ex)
        {
            ConnectionText.Text = "Fetch failed";
            ConnectionText.Foreground = System.Windows.Media.Brushes.Orange;
            StatusText.Text = $"HLTV error: {ex.Message}";
        }
        finally { _busy = false; }
    }
    private void ApplyFilter()
    {
        var view = System.Windows.Data.CollectionViewSource.GetDefaultView(MatchesGrid.ItemsSource);
        var q = SearchBox.Text.Trim();
        view.Filter = o => o is MatchItem m && (q.Length == 0 || m.DisplayName.Contains(q, StringComparison.OrdinalIgnoreCase) || m.Event.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
    private async void Refresh_Click(object sender, RoutedEventArgs e) => await LoadMatches(false);
    private void Follow_Click(object sender, RoutedEventArgs e)
    {
        foreach (var m in MatchesGrid.SelectedItems.OfType<MatchItem>()) _following.Add(m.Id);
        FollowingText.Text = _following.Count.ToString();
        StatusText.Text = $"Following {_following.Count} matches";
    }
    private static void Notify(string title, string body)
    {
        try { new ToastContentBuilder().AddText(title).AddText(body).Show(); } catch { }
    }
}
