using CoinMatter.Domain.Interfaces;
using CoinMatter.Domain.Entities;

namespace CoinMatter.Infrastructure.Data.Repositories
{
    // Đảm bảo tên class là PlayerRepository và interface là IPlayerRepository
    public class PlayerRepository : IPlayerRepository
    {
        private static List<Player> _players = new List<Player>
        {
            new Player { 
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), 
                Name = "PlayerOne", 
                Coins = 50000, 
                CreatedAt = DateTime.UtcNow 
            }
        };

public async Task<Player?> GetPlayerAsync(Guid id)
{
    // LOG 1: Kiểm tra xem list có bị trống không
    Console.WriteLine($"[DEBUG] List đang có: {_players.Count} player.");

    // LOG 2: Xem ID truyền vào và ID trong máy có giống nhau không
    if (_players.Count > 0)
    {
        Console.WriteLine($"[DEBUG] ID truyen vao: {id}");
        Console.WriteLine($"[DEBUG] ID trong List: {_players[0].Id}");
    }

    // Dùng Equals để so sánh chính xác kiểu Guid
    return _players.FirstOrDefault(p => p.Id.Equals(id));
}

        public async Task UpdateCoinsAsync(Guid id, long amount)
        {
            var player = _players.FirstOrDefault(p => p.Id == id);
            if (player != null) player.Coins = amount;
            await Task.CompletedTask;
        }

        public async Task AddAsync(Player player)
        {
            _players.Add(player);
            await Task.CompletedTask;
        }
    }
}