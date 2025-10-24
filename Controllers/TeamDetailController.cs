using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldCupPredictor.API.Dtos;
using WorldCupPredictor.API.Models;
using WorldCupPredictor.API.Data;

namespace WorldCupPredictor.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class TeamDetailController : ControllerBase
  {
    private readonly AppDbContext _context;

    public TeamDetailController(AppDbContext context)
    {
      _context = context;
    }

    [HttpGet("{teamId}")]
    public async Task<IActionResult> GetTeamDetails(int teamId)
    {
      var team = await _context.Teams
          .Include(t => t.Stats)
          .FirstOrDefaultAsync(t => t.Id == teamId && t.Rank != null);

      if (team == null)
        return NotFound("Team not found or has no Rank");

      var homeMatches = await _context.Matches
          .Where(m => m.HomeTeamId == teamId)
          .Include(m => m.HomeTeam)
          .Include(m => m.AwayTeam)
          .ToListAsync();

      var awayMatches = await _context.Matches
          .Where(m => m.AwayTeamId == teamId)
          .Include(m => m.HomeTeam)
          .Include(m => m.AwayTeam)
          .ToListAsync();

      var allMatches = homeMatches.Concat(awayMatches).ToList();

      var tournamentYears = allMatches.Select(m => m.TournamentYear).Distinct();
      var tournaments = await _context.Tournaments
          .Where(tr => tournamentYears.Contains(tr.Year))
          .ToListAsync();

      var tournamentDtos = tournaments.Select(tr => new TournamentDto
      {
        Year = tr.Year,
        Name = tr.Name,
        Host = tr.Host,
        Matches = allMatches
              .Where(m => m.TournamentYear == tr.Year)
              .Select(m => new MatchDto
              {
                MatchId = m.Id,
                HomeTeam = m.HomeTeam?.Name ?? "Unknown",
                HomeTeamCode = m.HomeTeam?.CountryCode ?? "UNK",
                AwayTeam = m.AwayTeam?.Name ?? "Unknown",
                AwayTeamCode = m.AwayTeam?.CountryCode ?? "UNK",
                HomeGoals = m.HomeGoals,
                AwayGoals = m.AwayGoals
              })
              .OrderBy(m => m.MatchId)
              .ToList()
      }).ToList();

      var dto = new TeamDetailDto
      {
        TeamId = team.Id,
        TeamName = team.Name,
        CountryCode = team.CountryCode,
        Rank = team.Rank,
        WorldCupWins = team.WorldCupWins,
        Wins = team.Stats?.Wins ?? 0,
        Draws = team.Stats?.Draws ?? 0,
        Losses = team.Stats?.Losses ?? 0,
        FormScore = team.Stats?.FormScore ?? 0,
        Probability = team.Stats?.Probability ?? 0,
        Tournaments = tournamentDtos
      };

      return Ok(dto);
    }
  }

}
