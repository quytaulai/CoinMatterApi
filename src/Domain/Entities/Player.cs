using System.Dynamic;
using System.Globalization;

namespace CoinMatter.Domain.Entities
{
    public class Player
    {
        public Guid Id { get; set; }
        public string Name { get; set; }= string.Empty;
        public long Coins { get; set; }
        public int Spins { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}