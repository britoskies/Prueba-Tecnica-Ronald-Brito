using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Unilink.Roulette.Application.Dtos;
using Unilink.Roulette.Application.Interfaces;

namespace Unilink.Roulette.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class PrizeController : ControllerBase
    {
        private readonly IPrizeService _prize;
        private readonly IValidator<PrizeRequestDto> _validator;

        public PrizeController(IPrizeService prize, IValidator<PrizeRequestDto> validator)
        {
            _prize = prize;
            _validator = validator;
        }

        [HttpPost]
        public IActionResult Calculate([FromBody] PrizeRequestDto request)
        {
            var validatedReq = _validator.Validate(request);
            if (!validatedReq.IsValid) return BadRequest(validatedReq.Errors.Select(e => e.ErrorMessage));
            var result = _prize.Calculate(request);
            return Ok(result);
        }
    }
}
