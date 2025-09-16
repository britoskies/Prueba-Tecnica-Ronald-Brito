using Microsoft.EntityFrameworkCore;
using Unilink.Roulette.Domain.Entities;

namespace Unilink.Roulette.Infrastructure.Persistence
{
    public class RouletteDbContext : DbContext
    {
        public DbSet<UserBalance> UserBalances => Set<UserBalance>();

        public RouletteDbContext(DbContextOptions<RouletteDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var ub = modelBuilder.Entity<UserBalance>();
            ub.ToTable("UserBalances");
            ub.HasKey(x => x.Id);
            ub.Property(x => x.NameRaw).IsRequired().HasMaxLength(100);
            ub.Property(x => x.NormalizedName).IsRequired().HasMaxLength(100);
            ub.Property(x => x.Balance).HasColumnType("decimal(18,2)");
            ub.HasIndex(x => x.NormalizedName).IsUnique();
        }
    }
}
