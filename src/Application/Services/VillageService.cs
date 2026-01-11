using CoinMatter.Domain.Interfaces;
using CoinMatter.Application.DTOs;
using CoinMatter.Application.Interfaces;

namespace CoinMatter.Application.Services
{
    public class VillageService : IVillageService
    {
        private readonly IVillageRepository _villageRepo;
        private readonly IPlayerRepository _playerRepo;

        public VillageService(IVillageRepository villageRepo, IPlayerRepository playerRepo)
        {
            _villageRepo = villageRepo;
            _playerRepo = playerRepo;
        }

        // 1. Phải có hàm này thì mới hết lỗi "does not implement GetVillageInfoAsync"
        public async Task<VillageDto?> GetVillageInfoAsync(Guid id)
        {
            var village = await _villageRepo.GetVillageAsync(id);
            if (village == null) return null;

            return new VillageDto
            {
                Id = village.Id,
                Name = village.Name,
                Level = village.Level
            };
        }

        // 2. Sửa tên từ "Upgrand" thành "Upgrade" để khớp với Interface
        public async Task<VillageUpgradeResponse?> UpgradeVillageAsync(Guid playerId, Guid villageId)
        {
            var player = await _playerRepo.GetPlayerAsync(playerId);
            var village = await _villageRepo.GetVillageAsync(villageId);

            if (player == null || village == null)
            {
                
                return null;
            }
            long upgradeCost = village.Level*1000;
            if (player.Coins >= upgradeCost)
            {
                player.Coins -= upgradeCost;
                village.Level++;

                await _playerRepo.UpdateCoinsAsync(playerId, player.Coins);
                await _villageRepo.UpdateLevelAsync(villageId, village.Level);
                    Console.WriteLine("Upgrade successful.");   
                    return new VillageUpgradeResponse
                    {
                        VillageId = village.Id,
                        NewLevel = village.Level,
                        RemainingCoins = player.Coins,
                        Message = "Upgrade thành công."
                    };
            }
            Console.WriteLine("Not enough coins to upgrade.");
            return null;
        }
    }
}