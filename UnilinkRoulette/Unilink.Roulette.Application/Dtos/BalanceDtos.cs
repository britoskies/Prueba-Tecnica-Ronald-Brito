namespace Unilink.Roulette.Application.Dtos
{
    public sealed class BalanceSaveRequestDto
    {
        public string Name { get; init; } = default!;

        // Adds or subtracts from the current balance
        public decimal AmountDelta { get; init; }
    }

    public sealed class BalanceResponseDto
    {
        public string Name { get; init; } = default!;
        public decimal Balance { get; init; }
    }
}
