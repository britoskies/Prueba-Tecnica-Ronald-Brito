using Unilink.Roulette.Domain.Entities;

namespace Unilink.Roulette.Application.Interfaces
{
    public interface IUserBalanceRepository
    {
        Task<UserBalance?> GetByNormalizedNameAsync(string normalizedName);
        Task AddAsync(UserBalance entity);
        Task UpdateAsync(UserBalance entity);
    }
}
