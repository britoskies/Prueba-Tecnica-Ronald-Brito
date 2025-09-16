using Unilink.Roulette.Application.Dtos;
using Unilink.Roulette.Application.Interfaces;
using Unilink.Roulette.Domain.Enums;

namespace Unilink.Roulette.Application.Services
{
    public sealed class RouletteService : IRouletteService
    {
        private readonly Random _rnd = new();

        public SpinResultDto Spin()
        {
            var number = _rnd.Next(0, 37);
            ColorType? color = null;
            ParityType? parity = null;

            if (number != 0)
            {
                // Only ask for color and parity if number is not 0
                color = (number % 2 == 0) ? ColorType.Red : ColorType.Black;
                parity = (number % 2 == 0) ? ParityType.Even : ParityType.Odd;
            }

            return new SpinResultDto
            {
                Number = number,
                Color = color?.ToString().ToLowerInvariant(),
                Parity = parity?.ToString().ToLowerInvariant()
            };
        }
    }
}
