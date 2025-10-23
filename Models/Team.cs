namespace WorldCupPredictor.API.Models
{
  public class Team
  {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public int? Rank { get; set; }

    public int? WorldCupWins { get; set; }

    // Navigation properties
    public ICollection<Match>? HomeMatches { get; set; }
    public ICollection<Match>? AwayMatches { get; set; }
    public TeamStats? Stats { get; set; }
  }
}
