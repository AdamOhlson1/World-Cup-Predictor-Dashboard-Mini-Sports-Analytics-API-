using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldCupPredictor.API.Dtos;
using WorldCupPredictor.API.Models;
using WorldCupPredictor.API.Data;

namespace WorldCupPredictor.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class PredictionController : ControllerBase
  {
    private readonly AppDbContext _context;

    public PredictionController(AppDbContext context)
    {
      _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetPredictions()
    {
      // Hämtar alla lag inklusive statistik
      var teams = await _context.Teams
          .Include(t => t.Stats)
          .Where(t => t.Rank != null) // filtrera bort lag utan Rank
          .ToListAsync();

      // Mappning till DTO
      var dtoList = teams
          .Select(t => new TeamPredictionDto
          {
            TeamId = t.Id,
            TeamName = t.Name,
            CountryCode = t.CountryCode,
            Probability = t.Stats?.Probability ?? 0,
            Rank = t.Rank!.Value
          })
          .OrderByDescending(t => t.Probability)
          .ToList();

      return Ok(dtoList);
    }


  }
}
