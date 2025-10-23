using Microsoft.AspNetCore.Mvc;
using WorldCupPredictor.API.Services;

namespace WorldCupPredictor.API.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class ImportController : ControllerBase
  {
    private readonly OpenFootballService _service;

    public ImportController(OpenFootballService service)
    {
      _service = service;
    }

    [HttpPost("teams-tournaments")]
    public async Task<IActionResult> ImportTeamsAndTournaments()
    {
      await _service.ImportTeamsAndTournaments();
      return Ok("Teams och Tournaments importerade utan dubletter, inklusive CountryCode och Rank.");
    }

    [HttpPost("matches")]
    public async Task<IActionResult> ImportMatches()
    {
      await _service.ImportMatches();
      return Ok("Alla VM-matcher importerade.");
    }
  }
}
