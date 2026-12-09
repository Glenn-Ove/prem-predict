using Microsoft.AspNetCore.Mvc;
using PremPredict.Api.Services;

namespace PremPredict.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FootballController : ControllerBase
    {
        private readonly FootballDataService _footballDataService;

        public FootballController(
            FootballDataService footballDataService)
        {
            _footballDataService = footballDataService;
        }

        [HttpGet("matches")]
        public async Task<IActionResult> GetMatches()
        {
            return Ok(await _footballDataService.GetMatches());    
        }
    }
}
