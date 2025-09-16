using System.Threading.Tasks;
using Unilink.Roulette.Application.Dtos;

namespace Unilink.Roulette.Application.Interfaces
{
    public interface IBalanceService
    {
        Task<BalanceResponseDto> GetAsync(string name);
        Task<BalanceResponseDto> ApplyDeltaAsync(string name, decimal amountDelta);
    }
}
