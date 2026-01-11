using CoinMatter.Application.DTOs;
// Giúp sửa lỗi AspNetCore, ControllerBase, ApiController
using CoinMatter.Application.Interfaces;
namespace CoinMatter.Application.Interfaces
{
    public interface IVillageService
    {
        Task<VillageDto?> GetVillageInfoAsync(Guid id);
        Task<VillageUpgradeResponse?> UpgradeVillageAsync(Guid id , Guid VillageId);

    }
}