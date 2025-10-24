namespace WorldCupPredictor.API.Dtos
{
  public class TeamPredictionDto
  {
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public double Probability { get; set; }
    public int Rank { get; set; }
  }
}
