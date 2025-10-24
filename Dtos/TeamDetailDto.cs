public class TeamDetailDto
{
  public int TeamId { get; set; }
  public string TeamName { get; set; } = string.Empty;
  public string CountryCode { get; set; } = string.Empty;
  public int? Rank { get; set; }
  public int? WorldCupWins { get; set; }

  // Stats
  public int Wins { get; set; }
  public int Draws { get; set; }
  public int Losses { get; set; }
  public double FormScore { get; set; }
  public double Probability { get; set; }

  public int TotalMatches => Wins + Draws + Losses;

  // Turneringar med matcher
  public List<TournamentDto> Tournaments { get; set; } = new();
}

public class TournamentDto
{
  public int Year { get; set; } // Unik id
  public string Name { get; set; } = "";
  public string Host { get; set; } = "";

  public List<MatchDto> Matches { get; set; } = new();
}

public class MatchDto
{
  public int MatchId { get; set; }

  public string HomeTeam { get; set; } = "";
  public string HomeTeamCode { get; set; } = "";
  public string AwayTeam { get; set; } = "";
  public string AwayTeamCode { get; set; } = "";

  public int HomeGoals { get; set; }
  public int AwayGoals { get; set; }
}
