namespace MATCHPOINT;
public sealed class MatchItem
{
    public string Id { get; set; } = "";
    public string Team1 { get; set; } = "TBD";
    public string Team2 { get; set; } = "TBD";
    public string Event { get; set; } = "HLTV";
    public string Time { get; set; } = "";
    public string Score { get; set; } = "";
    public string Status { get; set; } = "UPCOMING";
    public string Url { get; set; } = "";
    public string DisplayName => $"{Team1}  vs  {Team2}";
}
