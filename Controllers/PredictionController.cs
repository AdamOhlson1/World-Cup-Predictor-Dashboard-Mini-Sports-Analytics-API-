using Microsoft.AspNetCore.Mvc;
using WorldCupPredictor.API.Services;

namespace WorldCupPredictor.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class PredictionController : ControllerBase
  {
    private readonly PredictionService _predictionService;

    public PredictionController(PredictionService predictionService)
    {
      _predictionService = predictionService;
    }

    // GET: api/Prediction
    [HttpGet]
    public async Task<IActionResult> GetPredictions()
    {
      var predictions = await _predictionService.GetTeamPredictionsAsync();
      return Ok(predictions);
    }

    // GET: api/Prediction/{teamId}
    [HttpGet("{teamId}")]
    public async Task<IActionResult> GetTeamPrediction(int teamId)
    {
      var predictions = await _predictionService.GetTeamPredictionsAsync();
      var teamPrediction = predictions.FirstOrDefault(p => p.TeamId == teamId);

      if (teamPrediction == null)
        return NotFound("Team not found");

      return Ok(teamPrediction);
    }
  }
}
