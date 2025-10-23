namespace WorldCupPredictor.API.Models
{
  public class TeamStats
  {
    public int Id { get; set; }
    public int TeamId { get; set; }

    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }

    public double FormScore { get; set; }
    public double Probability { get; set; }

    // Navigation property
    public Team? Team { get; set; }
  }
}
