using Unilink.Roulette.Application.Dtos;
using Unilink.Roulette.Application.Interfaces;
using Unilink.Roulette.Domain.Entities;

namespace Unilink.Roulette.Application.Services
{
    public sealed class BalanceService : IBalanceService
    {
        private readonly IUserBalanceRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public BalanceService(IUserBalanceRepository repo, IUnitOfWork uow)
        {
            _repo = repo;
            _unitOfWork = uow;
        }

        public async Task<BalanceResponseDto> GetAsync(string name)
        {
            var normalized = name.Trim().ToUpperInvariant();
            var entity = await _repo.GetByNormalizedNameAsync(normalized);
            if (entity is null) entity = new UserBalance(name, 0m);
            return new BalanceResponseDto { Name = entity.NameRaw, Balance = entity.Balance };
        }

        public async Task<BalanceResponseDto> ApplyDeltaAsync(string name, decimal amountDelta)
        {
            var normalized = name.Trim().ToUpperInvariant();
            var entity = await _repo.GetByNormalizedNameAsync(normalized);

            if (entity is null)
            {
                entity = new UserBalance(name, 0m);
                entity.ApplyDelta(amountDelta);
                await _repo.AddAsync(entity);
            }
            else
            {
                entity.ApplyDelta(amountDelta);
                await _repo.UpdateAsync(entity);
            }

            await _unitOfWork.SaveChangesAsync();
            return new BalanceResponseDto { Name = entity.NameRaw, Balance = entity.Balance };
        }
    }
}
