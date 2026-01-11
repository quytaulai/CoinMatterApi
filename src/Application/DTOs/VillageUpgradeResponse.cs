using CoinMatter.Application.DTOs;
using CoinMatter.Domain.Entities;
namespace CoinMatter.Application.DTOs
{
    public class VillageUpgradeResponse
    {
        public Guid VillageId { get; set; }
        public int NewLevel { get; set; }
         public long RemainingCoins { get; set; }
         public string Message { get; set; } = string.Empty;
       
    }
}