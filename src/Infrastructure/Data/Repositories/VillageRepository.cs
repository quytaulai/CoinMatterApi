using CoinMatter.Domain.Interfaces;
using CoinMatter.Domain.Entities;
namespace CoinMatter.Infrastructure.Data.Repositories
{
   public class VillageRepository: IVillageRepository
    {
        public static List<Village>_villages =new List<Village>
        {
            new Village{Id= Guid.Parse("10000000-0000-0000-0000-000000000001"), Name="VillageOne", Level=1},
        };
        public async Task<Village?> GetVillageAsync (Guid id)
        {
            return _villages.FirstOrDefault(v => v.Id == id);
        }
        public async Task UpdateLevelAsync (Guid id , int level)
        {
            var village = _villages.FirstOrDefault (v => v.Id == id);
            if (village != null)
            {
                village.Level = level;
            }
            await Task.CompletedTask;
        }
        public async Task AddAsync (Village village)
        {
            _villages.Add (village);
            await Task.CompletedTask;
        }
    }
}