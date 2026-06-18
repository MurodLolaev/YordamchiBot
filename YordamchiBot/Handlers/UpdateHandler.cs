using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using YordamchiBot.Services;

namespace YordamchiBot.Handlers;

public class UpdateHandler
{
    private readonly ITelegramBotClient _bot;
    private readonly OrganizationService _orgService;
    private readonly ILogger<UpdateHandler> _logger;

    public UpdateHandler(ITelegramBotClient bot, OrganizationService orgService, ILogger<UpdateHandler> logger)
    {
        _bot = bot;
        _orgService = orgService;
        _logger = logger;
    }

    public async Task HandleAsync(Update update)
    {
        if (update.Type == UpdateType.Message && update.Message?.Text != null)
            await HandleMessageAsync(update.Message);
        else if (update.Type == UpdateType.CallbackQuery && update.CallbackQuery != null)
            await HandleCallbackAsync(update.CallbackQuery);
    }

    // ── Текстовые сообщения ──────────────────────────────────────────────
    private async Task HandleMessageAsync(Message message)
    {
        var chatId = message.Chat.Id;
        var text = message.Text!.Trim();

        switch (text)
        {
            case "/start":
                await SendWelcomeAsync(chatId);
                break;
            case "/help":
                await SendHelpAsync(chatId);
                break;
            default:
                await SendMainMenuAsync(chatId);
                break;
        }
    }

    // ── Callback кнопки ──────────────────────────────────────────────────
    private async Task HandleCallbackAsync(CallbackQuery callback)
    {
        var chatId = callback.Message!.Chat.Id;
        var userId = callback.From.Id;
        var data = callback.Data ?? "";

        await _bot.AnswerCallbackQuery(callback.Id);

        switch (data)
        {
            case "menu":
                await SendMainMenuAsync(chatId);
                break;

            case "legal":
                await SendOrganizationsAsync(chatId, "юридическая", "⚖️ Юридическая помощь");
                await _orgService.UpdateSessionAsync(userId, "юридическая", "list");
                break;

            case "medical":
                await SendOrganizationsAsync(chatId, "медицина", "💊 Медицинская помощь");
                await _orgService.UpdateSessionAsync(userId, "медицина", "list");
                break;

            case "education":
                await SendOrganizationsAsync(chatId, "образование", "📚 Образование");
                await _orgService.UpdateSessionAsync(userId, "образование", "list");
                break;

            case "courses":
                await SendOrganizationsAsync(chatId, "курсы", "🎓 Курсы и ремёсла");
                await _orgService.UpdateSessionAsync(userId, "курсы", "list");
                break;

            case "business":
                await SendOrganizationsAsync(chatId, "бизнес", "💡 Бизнес и стартап");
                await _orgService.UpdateSessionAsync(userId, "бизнес", "list");
                break;

            case "benefits":
                await SendOrganizationsAsync(chatId, "льготы", "💰 Государственные льготы");
                await _orgService.UpdateSessionAsync(userId, "льготы", "list");
                break;

            case "food":
                await SendOrganizationsAsync(chatId, "питание", "🍞 Продукты и гуманитарная помощь");
                await _orgService.UpdateSessionAsync(userId, "питание", "list");
                break;

            case "women":
                await SendOrganizationsAsync(chatId, "женщины", "👩 Помощь женщинам");
                await _orgService.UpdateSessionAsync(userId, "женщины", "list");
                break;

            case "work":
                await SendOrganizationsAsync(chatId, "работа", "💼 Работа и занятость");
                await _orgService.UpdateSessionAsync(userId, "работа", "list");
                break;

            default:
                // Детальная карточка организации: "org_5"
                if (data.StartsWith("org_") && int.TryParse(data[4..], out int orgId))
                    await SendOrgDetailAsync(chatId, orgId);
                break;
        }
    }

    // ── Приветствие ──────────────────────────────────────────────────────
    private async Task SendWelcomeAsync(long chatId)
    {
        var text = """
            👋 Привет! Я *Ёрдамчи* — твой личный помощник.

            Я помогу найти *бесплатную помощь* в Душанбе:
            ⚖️ Юридическую консультацию
            💊 Медицинскую помощь
            📚 Образование и курсы
            💡 Поддержку для бизнеса и таланта
            💰 Государственные льготы и пособия
            🍞 Продукты и гуманитарную помощь

            Выбери раздел ниже 👇
            """;

        await _bot.SendMessage(chatId, text, parseMode: ParseMode.Markdown,
            replyMarkup: BuildMainMenu());
    }

    private async Task SendHelpAsync(long chatId)
    {
        var text = """
            ℹ️ *Как пользоваться ботом:*

            1️⃣ Выбери нужный раздел из меню
            2️⃣ Смотри список организаций
            3️⃣ Нажми на организацию — получи адрес, телефон и инструкцию

            📞 Все организации предоставляют *бесплатную* помощь.

            Нажми /start чтобы вернуться в главное меню.
            """;

        await _bot.SendMessage(chatId, text, parseMode: ParseMode.Markdown);
    }

    private async Task SendMainMenuAsync(long chatId)
    {
        await _bot.SendMessage(chatId,
            "🏠 *Главное меню*\n\nВыбери нужный раздел:",
            parseMode: ParseMode.Markdown,
            replyMarkup: BuildMainMenu());
    }

    // ── Список организаций по категории ─────────────────────────────────
    private async Task SendOrganizationsAsync(long chatId, string category, string title)
    {
        var orgs = await _orgService.GetByCategoryAsync(category);

        if (!orgs.Any())
        {
            await _bot.SendMessage(chatId, "😔 По этому разделу пока нет данных.\n\nВозвращаемся в меню:",
                replyMarkup: BuildBackButton());
            return;
        }

        var buttons = orgs
            .Select(o => new[] { InlineKeyboardButton.WithCallbackData(
                $"📌 {o.Name}", $"org_{o.Id}") })
            .ToList();

        buttons.Add(new[] { InlineKeyboardButton.WithCallbackData("🏠 Главное меню", "menu") });

        await _bot.SendMessage(chatId,
            $"{title}\n\nНайдено организаций: *{orgs.Count}*\nВыбери чтобы узнать подробнее 👇",
            parseMode: ParseMode.Markdown,
            replyMarkup: new InlineKeyboardMarkup(buttons));
    }

    // ── Карточка организации ─────────────────────────────────────────────
    private async Task SendOrgDetailAsync(long chatId, int orgId)
    {
        var orgs = await _orgService.GetAllActiveAsync();
        var org = orgs.FirstOrDefault(o => o.Id == orgId);

        if (org == null)
        {
            await _bot.SendMessage(chatId, "❌ Организация не найдена.");
            return;
        }

        var free = org.IsFree ? "✅ Бесплатно" : "💵 Платно / Кредит";
        var website = string.IsNullOrEmpty(org.Website) ? "—" : org.Website;

        var text = $"""
            📌 *{org.Name}*

            🏷 Тип: {org.Type}
            👥 Кому помогает: {org.WhoHelps}
            📍 Адрес: {org.Address}
            📞 Телефон: {org.Phone}
            🌐 Сайт: {website}
            {free}

            📋 *Как обратиться:*
            {org.HowToApply}
            """;

        var buttons = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("⬅️ Назад к списку", "menu") },
            new[] { InlineKeyboardButton.WithCallbackData("🏠 Главное меню", "menu") }
        });

        await _bot.SendMessage(chatId, text, parseMode: ParseMode.Markdown, replyMarkup: buttons);
    }

    // ── Клавиатуры ───────────────────────────────────────────────────────
    private static InlineKeyboardMarkup BuildMainMenu()
    {
        return new InlineKeyboardMarkup(new[]
        {
            new[] {
                InlineKeyboardButton.WithCallbackData("⚖️ Юридическая помощь", "legal"),
                InlineKeyboardButton.WithCallbackData("💊 Медицина", "medical")
            },
            new[] {
                InlineKeyboardButton.WithCallbackData("📚 Образование", "education"),
                InlineKeyboardButton.WithCallbackData("🎓 Курсы / Ремёсла", "courses")
            },
            new[] {
                InlineKeyboardButton.WithCallbackData("💡 Бизнес и талант", "business"),
                InlineKeyboardButton.WithCallbackData("💰 Льготы и пособия", "benefits")
            },
            new[] {
                InlineKeyboardButton.WithCallbackData("🍞 Продукты / Помощь", "food"),
                InlineKeyboardButton.WithCallbackData("👩 Помощь женщинам", "women")
            },
            new[] {
                InlineKeyboardButton.WithCallbackData("💼 Работа и занятость", "work")
            }
        });
    }

    private static InlineKeyboardMarkup BuildBackButton()
    {
        return new InlineKeyboardMarkup(
            InlineKeyboardButton.WithCallbackData("🏠 Главное меню", "menu"));
    }
}
