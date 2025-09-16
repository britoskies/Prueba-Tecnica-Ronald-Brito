using System.Threading.Tasks;
using Unilink.Roulette.Application.Interfaces;

namespace Unilink.Roulette.Infrastructure.Persistence
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly RouletteDbContext _db;
        public UnitOfWork(RouletteDbContext db) => _db = db;
        public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
