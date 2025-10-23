using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldCupPredictor.API.Data;
using WorldCupPredictor.API.Models;

namespace WorldCupPredictor.API.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class TeamStatsController : ControllerBase
  {
    private readonly AppDbContext _context;

    public TeamStatsController(AppDbContext context)
    {
      _context = context;
    }

    // GET: api/TeamStats
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamStats>>> GetTeamStats()
    {
      return await _context.TeamStats.Include(s => s.Team).ToListAsync();
    }

    // GET: api/TeamStats/5
    [HttpGet("{teamId}")]
    public async Task<ActionResult<TeamStats>> GetStatsByTeam(int teamId)
    {
      var stats = await _context.TeamStats
          .Include(s => s.Team)
          .FirstOrDefaultAsync(s => s.TeamId == teamId);

      if (stats == null)
        return NotFound();

      return stats;
    }

    // POST: api/TeamStats
    [HttpPost]
    public async Task<ActionResult<TeamStats>> CreateStats(TeamStats stats)
    {
      var teamExists = await _context.Teams.AnyAsync(t => t.Id == stats.TeamId);
      if (!teamExists)
        return BadRequest("Lag måste existera innan stats kan skapas.");

      _context.TeamStats.Add(stats);
      await _context.SaveChangesAsync();

      return CreatedAtAction(nameof(GetStatsByTeam), new { teamId = stats.TeamId }, stats);
    }

    // PUT: api/TeamStats/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStats(int id, TeamStats stats)
    {
      if (id != stats.Id)
        return BadRequest();

      _context.Entry(stats).State = EntityState.Modified;

      try
      {
        await _context.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException)
      {
        if (!_context.TeamStats.Any(s => s.Id == id))
          return NotFound();
        else
          throw;
      }

      return NoContent();
    }

    // DELETE: api/TeamStats/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStats(int id)
    {
      var stats = await _context.TeamStats.FindAsync(id);
      if (stats == null)
        return NotFound();

      _context.TeamStats.Remove(stats);
      await _context.SaveChangesAsync();

      return NoContent();
    }
  }
}
