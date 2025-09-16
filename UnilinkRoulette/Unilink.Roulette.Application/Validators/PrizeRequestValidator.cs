using FluentValidation;
using Unilink.Roulette.Application.Dtos;
using Unilink.Roulette.Domain.Enums;

namespace Unilink.Roulette.Application.Validators
{
    public sealed class PrizeRequestValidator : AbstractValidator<PrizeRequestDto>
    {
        public PrizeRequestValidator()
        {
            RuleFor(x => x.BetAmount).GreaterThan(0m);

            When(x => x.BetKind == BetKind.ColorOnly, () =>
            {
                RuleFor(x => x.Color).NotNull();
            });

            When(x => x.BetKind == BetKind.ParityAndColor, () =>
            {
                RuleFor(x => x.Color).NotNull();
                RuleFor(x => x.Parity).NotNull();
            });

            When(x => x.BetKind == BetKind.NumberAndColor, () =>
            {
                RuleFor(x => x.Number).NotNull().InclusiveBetween(0, 36);
                RuleFor(x => x.Color).NotNull();
            });
        }
    }
}
