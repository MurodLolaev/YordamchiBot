using Microsoft.EntityFrameworkCore;
using Telegram.Bot;
using YordamchiBot.Data;
using YordamchiBot.Handlers;
using YordamchiBot.Services;

var builder = WebApplication.CreateBuilder(args);

// Telegram Bot
var token = builder.Configuration["BotToken"]
    ?? throw new Exception("BotToken не указан в appsettings.json");
builder.Services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(token));

// Database
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Services
builder.Services.AddScoped<OrganizationService>();
builder.Services.AddScoped<UpdateHandler>();
builder.Services.AddHostedService<BotService>();

var app = builder.Build();

// Авто-миграция при запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();