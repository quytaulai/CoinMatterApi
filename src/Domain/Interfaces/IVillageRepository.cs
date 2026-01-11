using CoinMatter.Domain.Entities;
namespace CoinMatter.Domain.Interfaces
{
    public interface IVillageRepository
    {
        Task<Village?> GetVillageAsync (Guid id);
        Task AddAsync (Village village);
        Task UpdateLevelAsync (Guid id, int level);
    }
}