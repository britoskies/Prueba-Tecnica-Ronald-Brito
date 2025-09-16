using Unilink.Roulette.Domain.Enums;

namespace Unilink.Roulette.Application.Dtos
{
    public sealed class PrizeRequestDto
    {
        public BetKind BetKind { get; init; }
        public decimal BetAmount { get; init; }
        public int? Number { get; init; }
        public ColorType? Color { get; init; }
        public ParityType? Parity { get; init; }
        public int SpinNumber { get; init; }
        public ColorType? SpinColor { get; init; }
        public ParityType? SpinParity { get; init; }
    }

    public sealed class PrizeResponseDto
    {
        public bool Won { get; init; }

        // 0.5x | 1x | 3x | 0
        public decimal Prize { get; init; }
    }
}
