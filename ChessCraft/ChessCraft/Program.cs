using ChessCraft.Interfaces.Services;
using ChessCraft.Models;
using ChessCraft.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database
builder.Services.AddDbContext<ChessCraftContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ChessCraftContext")));

// Application services
builder.Services.AddScoped<IChessProblemService, ChessProblemService>();
builder.Services.AddScoped<ILichessPuzzleCsvService, LichessPuzzleCsvService>();
builder.Services.AddScoped<ILichessPuzzleConverter, LichessPuzzleConverter>();
builder.Services.AddScoped<ILichessPuzzleService, LichessPuzzleService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();