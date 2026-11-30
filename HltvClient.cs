using HtmlAgilityPack;
using System.Net;
using System.Text.RegularExpressions;

namespace MATCHPOINT;
public sealed class HltvClient
{
    private readonly HttpClient _http = new(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All });
    public HltvClient()
    {
        _http.Timeout = TimeSpan.FromSeconds(18);
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/124 Safari/537.36");
        _http.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
        _http.DefaultRequestHeaders.AcceptLanguage.ParseAdd("en-US,en;q=0.9");
    }
    public async Task<List<MatchItem>> GetMatchesAsync(CancellationToken ct = default)
    {
        using var response = await _http.GetAsync("https://www.hltv.org/matches", ct);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync(ct);
        var doc = new HtmlDocument(); doc.LoadHtml(html);
        var result = new List<MatchItem>();
        var seen = new HashSet<string>();
        var nodes = doc.DocumentNode.SelectNodes("//a[contains(@href,'/matches/')]");
        if (nodes == null) return result;
        foreach (var a in nodes)
        {
            var href = a.GetAttributeValue("href", "");
            var match = Regex.Match(href, @"/matches/(\d+)/");
            if (!match.Success || !seen.Add(match.Groups[1].Value)) continue;
            var text = HtmlEntity.DeEntitize(a.InnerText);
            text = Regex.Replace(text, @"\s+", " ").Trim();
            var teams = ExtractTeams(a);
            if (teams.Item1 == "TBD" && teams.Item2 == "TBD")
            {
                var parts = text.Split(" vs ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2) teams = (parts[0], parts[1]);
            }
            result.Add(new MatchItem {
                Id = match.Groups[1].Value, Team1 = teams.Item1, Team2 = teams.Item2,
                Event = "HLTV match", Time = "See match page", Status = "SCHEDULED",
                Url = "https://www.hltv.org" + href
            });
        }
        return result;
    }
    private static (string,string) ExtractTeams(HtmlNode a)
    {
        var names = a.SelectNodes(".//*[contains(@class,'teamName') or contains(@class,'matchTeamName')]");
        if (names != null)
        {
            var list = names.Select(n => Regex.Replace(HtmlEntity.DeEntitize(n.InnerText), @"\s+", " ").Trim())
                .Where(s => s.Length > 0).Distinct().Take(2).ToList();
            if (list.Count == 2) return (list[0], list[1]);
        }
        return ("TBD","TBD");
    }
}
