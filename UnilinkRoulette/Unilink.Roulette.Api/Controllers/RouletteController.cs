using Microsoft.AspNetCore.Mvc;
using Unilink.Roulette.Application.Interfaces;

namespace Unilink.Roulette.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class RouletteController : ControllerBase
    {
        private readonly IRouletteService _roulette;
        public RouletteController(IRouletteService roulette) => _roulette = roulette;

        [HttpGet("spin")]
        public IActionResult Spin() => Ok(_roulette.Spin());
    }
}
