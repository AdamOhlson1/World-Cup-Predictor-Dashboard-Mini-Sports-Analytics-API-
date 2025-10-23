using WorldCupPredictor.API.Data;
using WorldCupPredictor.API.Models;
using Microsoft.EntityFrameworkCore;

namespace WorldCupPredictor.API.Services
{
  public class PredictionService
  {
    private readonly AppDbContext _context;

    public PredictionService(AppDbContext context)
    {
      _context = context;
    }

    public async Task<List<TeamPrediction>> GetTeamPredictionsAsync()
    {
      var teams = await _context.Teams
          .Include(t => t.HomeMatches)
          .Include(t => t.AwayMatches)
          .ToListAsync();

      if (!teams.Any()) return new List<TeamPrediction>();

      int maxWins = teams.Max(t => t.WorldCupWins ?? 0);
      var predictions = new List<TeamPrediction>();

      foreach (var team in teams)
      {
        // --- Rank score (0–1) ---
        double rankScore = team.Rank.HasValue && team.Rank.Value > 0
          ? 1.0 / team.Rank.Value
          : 0.0;

        // --- Matchbaserad poäng ---
        var (wins, draws, losses, formScore) = CalculateMatchStats(team);

        // --- World Cup Wins score (normaliserat) ---
        double winsScore = maxWins > 0
          ? (double)(team.WorldCupWins ?? 0) / maxWins
          : 0.0;

        // --- Kombinerad sannolikhet (40/40/20) ---
        double probability = (rankScore * 0.40) + (formScore * 0.40) + (winsScore * 0.20);

        // --- Spara i TeamStats-tabellen ---
        var existingStats = await _context.TeamStats.FirstOrDefaultAsync(s => s.TeamId == team.Id);
        if (existingStats == null)
        {
          _context.TeamStats.Add(new TeamStats
          {
            TeamId = team.Id,
            Wins = wins,
            Draws = draws,
            Losses = losses,
            FormScore = Math.Round(formScore, 4),
            Probability = Math.Round(probability, 4)
          });
        }
        else
        {
          existingStats.Wins = wins;
          existingStats.Draws = draws;
          existingStats.Losses = losses;
          existingStats.FormScore = Math.Round(formScore, 4);
          existingStats.Probability = Math.Round(probability, 4);
        }

        predictions.Add(new TeamPrediction
        {
          TeamId = team.Id,
          TeamName = team.Name,
          Probability = Math.Round(probability, 4)
        });
      }

      await _context.SaveChangesAsync();

      return predictions
        .OrderByDescending(p => p.Probability)
        .ToList();
    }

    private (int wins, int draws, int losses, double formScore) CalculateMatchStats(Team team)
    {
      var allMatches = team.HomeMatches
        .Concat(team.AwayMatches ?? Enumerable.Empty<Match>())
        .Where(m => m.TournamentYear >= 1930)
        .ToList();

      if (!allMatches.Any()) return (0, 0, 0, 0.0);

      int wins = 0, draws = 0, losses = 0;

      foreach (var match in allMatches)
      {
        bool isHome = match.HomeTeamId == team.Id;

        int goalsFor = isHome ? match.HomeGoals : match.AwayGoals;
        int goalsAgainst = isHome ? match.AwayGoals : match.HomeGoals;

        if (goalsFor > goalsAgainst) wins++;
        else if (goalsFor == goalsAgainst) draws++;
        else losses++;
      }

      double totalPoints = wins + (draws * 0.5);
      double formScore = totalPoints / allMatches.Count;

      return (wins, draws, losses, formScore);
    }
  }

  public class TeamPrediction
  {
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public double Probability { get; set; }
  }
}
