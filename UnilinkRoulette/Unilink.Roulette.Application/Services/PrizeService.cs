using Unilink.Roulette.Application.Dtos;
using Unilink.Roulette.Application.Interfaces;
using Unilink.Roulette.Domain.Enums;

namespace Unilink.Roulette.Application.Services
{
    public sealed class PrizeService : IPrizeService
    {
        public PrizeResponseDto Calculate(PrizeRequestDto dto)
        {
            var won = false;

            switch (dto.BetKind)
            {
                case BetKind.ColorOnly:
                    won = dto.SpinColor.HasValue && dto.Color.HasValue && dto.SpinColor == dto.Color;
                    return new PrizeResponseDto { Won = won, Prize = won ? dto.BetAmount * 0.5m : 0m };

                case BetKind.ParityAndColor:
                    won = dto.SpinColor.HasValue && dto.SpinParity.HasValue &&
                          dto.Color.HasValue && dto.Parity.HasValue &&
                          dto.SpinColor == dto.Color && dto.SpinParity == dto.Parity;
                    return new PrizeResponseDto { Won = won, Prize = won ? dto.BetAmount : 0m };

                case BetKind.NumberAndColor:
                    won = dto.Number.HasValue && dto.Color.HasValue &&
                          dto.SpinNumber == dto.Number.Value &&
                          dto.SpinColor.HasValue && dto.SpinColor == dto.Color;
                    return new PrizeResponseDto { Won = won, Prize = won ? dto.BetAmount * 3m : 0m };

                default:
                    return new PrizeResponseDto { Won = false, Prize = 0m };
            }
        }
    }
}
