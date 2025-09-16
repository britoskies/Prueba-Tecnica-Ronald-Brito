using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Unilink.Roulette.Application.Dtos;
using Unilink.Roulette.Application.Interfaces;
using Unilink.Roulette.Application.Services;
using Unilink.Roulette.Application.Validators;

namespace Unilink.Roulette.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IRouletteService, RouletteService>();
            services.AddScoped<IPrizeService, PrizeService>();
            services.AddScoped<IBalanceService, BalanceService>();

            services.AddScoped<IValidator<PrizeRequestDto>, PrizeRequestValidator>();
            return services;
        }
    }
}
