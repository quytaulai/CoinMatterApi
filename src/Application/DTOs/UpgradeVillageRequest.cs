using System.ComponentModel.DataAnnotations;
using System;
namespace CoinMatter.Application.DTOs
{
    public class UpgradeVillageRequest
    {
        [Required]
        public Guid PlayerId { get; set; }
        [Required]
        public Guid VillageId { get; set; }
    }
}