namespace Unilink.Roulette.Domain.Entities
{
    public class UserBalance
    {
        public int Id { get; set; }
        public string NameRaw { get; private set; } = default!;
        public string NormalizedName { get; private set; } = default!;
        public decimal Balance { get; private set; }

        private UserBalance() { }
        public UserBalance(string name, decimal initialBalance = 0m)
        {
            NameRaw = name.Trim();
            NormalizedName = NameRaw.ToUpperInvariant();
            Balance = initialBalance;
        }

        public void ApplyDelta(decimal amountDelta) => Balance += amountDelta;
    }
}
