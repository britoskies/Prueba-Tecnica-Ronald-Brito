using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Unilink.Roulette.Application.Interfaces;
using Unilink.Roulette.Infrastructure.Persistence;
using Unilink.Roulette.Infrastructure.Repositories;

namespace Unilink.Roulette.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
        {
            services.AddDbContext<RouletteDbContext>(opt =>
                opt.UseSqlServer(cfg.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUserBalanceRepository, UserBalanceRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
