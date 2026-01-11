using CoinMatter.Domain.Entities;
using CoinMatter.Domain.Interfaces;
namespace CoinMatter.Domain.Interfaces
{
    public interface IPlayerRepository
    {
        // lay thong tin nguoi choi theo id
        Task<Player?>GetPlayerAsync(Guid id);
        Task UpdateCoinsAsync(Guid id, long coins);
        Task AddAsync (Player player);

    }
}