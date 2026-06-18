using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using YordamchiBot.Handlers;

namespace YordamchiBot.Services;

public class BotService : BackgroundService
{
    private readonly ITelegramBotClient _bot;
    private readonly IServiceProvider _services;
    private readonly ILogger<BotService> _logger;

    public BotService(ITelegramBotClient bot, IServiceProvider services, ILogger<BotService> logger)
    {
        _bot = bot;
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = new ReceiverOptions
        {
            AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery }
        };

        _bot.StartReceiving(
            updateHandler: async (bot, update, ct) =>
            {
                using var scope = _services.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<UpdateHandler>();
                try { await handler.HandleAsync(update); }
                catch (Exception ex) { _logger.LogError(ex, "Ошибка обработки update"); }
            },
            errorHandler: (bot, ex, ct) =>
            {
                _logger.LogError(ex, "Ошибка Telegram polling");
                return Task.CompletedTask;
            },
            receiverOptions: options,
            cancellationToken: stoppingToken
        );

        _logger.LogInformation("✅ Бот запущен и слушает обновления...");
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
