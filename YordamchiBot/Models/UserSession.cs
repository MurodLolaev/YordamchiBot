namespace YordamchiBot.Models;

public class UserSession
{
    public int Id { get; set; }
    public long TelegramUserId { get; set; }
    public string? LastCategory { get; set; }
    public string? LastStep { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
