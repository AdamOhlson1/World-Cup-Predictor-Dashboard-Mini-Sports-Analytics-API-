namespace WorldCupPredictor.API.Models
{
  public class Match
  {
    public int Id { get; set; }

    public int HomeTeamId { get; set; }
    public int AwayTeamId { get; set; }

    public int HomeGoals { get; set; }
    public int AwayGoals { get; set; }
    public int TournamentYear { get; set; }

    // 🆕 Dessa behövs för API:t (temporära namn-fält)
    public string? HomeTeamName { get; set; }
    public string? AwayTeamName { get; set; }

    // Navigation
    public Team? HomeTeam { get; set; }
    public Team? AwayTeam { get; set; }
  }
}
