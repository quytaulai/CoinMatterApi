using CoinMatter.Domain.Interfaces;
using CoinMatter.Infrastructure.Data.Repositories;
using CoinMatter.Application.Interfaces;
using CoinMatter.Application.Services;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); // Để máy hiểu các file trong thư mục Controllers
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IPlayerRepository, PlayerRepository>();
builder.Services.AddSingleton<IVillageRepository, VillageRepository>();

// --- Nối dây điện cho tầng Application (Bộ não xử lý) ---
builder.Services.AddScoped<IVillageService, VillageService>();

var app = builder.Build();

// ==========================================================
// 2. CẤU HÌNH PIPELINE (Luồng xử lý yêu cầu)
// ==========================---================================


    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();

// Map các đường dẫn API
app.MapControllers();

app.Run();