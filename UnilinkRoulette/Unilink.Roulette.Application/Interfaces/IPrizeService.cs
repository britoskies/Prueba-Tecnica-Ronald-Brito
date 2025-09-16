using Unilink.Roulette.Application.Dtos;

namespace Unilink.Roulette.Application.Interfaces
{
    public interface IPrizeService
    {
        PrizeResponseDto Calculate(PrizeRequestDto request);
    }
}
