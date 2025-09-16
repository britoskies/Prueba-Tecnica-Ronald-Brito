using Microsoft.AspNetCore.Mvc;
using Unilink.Roulette.Application.Dtos;
using Unilink.Roulette.Application.Interfaces;

namespace Unilink.Roulette.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class BalancesController : ControllerBase
    {
        private readonly IBalanceService _balances;
        public BalancesController(IBalanceService balances) => _balances = balances;

        [HttpGet("{name}")]
        public async Task<ActionResult<BalanceResponseDto>> Get(string name)
            => Ok(await _balances.GetAsync(name));

        [HttpPost("save")]
        public async Task<ActionResult<BalanceResponseDto>> Save([FromBody] BalanceSaveRequestDto body)
            => Ok(await _balances.ApplyDeltaAsync(body.Name, body.AmountDelta));
    }
}
