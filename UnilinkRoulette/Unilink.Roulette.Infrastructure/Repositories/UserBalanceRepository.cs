using Microsoft.EntityFrameworkCore;
using Unilink.Roulette.Application.Interfaces;
using Unilink.Roulette.Domain.Entities;
using Unilink.Roulette.Infrastructure.Persistence;

namespace Unilink.Roulette.Infrastructure.Repositories
{
    public sealed class UserBalanceRepository : IUserBalanceRepository
    {
        private readonly RouletteDbContext _db;
        public UserBalanceRepository(RouletteDbContext db) => _db = db;

        public Task<UserBalance?> GetByNormalizedNameAsync(string normalizedName) =>
            _db.UserBalances.FirstOrDefaultAsync(x => x.NormalizedName == normalizedName);

        public async Task AddAsync(UserBalance entity) => await _db.UserBalances.AddAsync(entity);

        public Task UpdateAsync(UserBalance entity)
        {
            _db.UserBalances.Update(entity);
            return Task.CompletedTask;
        }
    }
}
