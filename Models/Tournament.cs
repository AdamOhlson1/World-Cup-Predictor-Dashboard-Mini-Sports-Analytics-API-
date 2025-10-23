namespace WorldCupPredictor.API.Models
{
  public class Tournament
  {
    public int Id { get; set; }
    public int Year { get; set; }
    public string Host { get; set; } = "";
    public string Name { get; set; } = "";
  }
}
