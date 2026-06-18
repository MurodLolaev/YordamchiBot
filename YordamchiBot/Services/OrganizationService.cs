using Microsoft.EntityFrameworkCore;
using YordamchiBot.Data;
using YordamchiBot.Models;

namespace YordamchiBot.Services;

public class OrganizationService
{
    private readonly AppDbContext _db;

    public OrganizationService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Organization>> GetByCategoryAsync(string category)
    {
        return await _db.Organizations
            .Where(o => o.IsActive && o.Category.Contains(category))
            .ToListAsync();
    }

    public async Task<List<Organization>> GetAllActiveAsync()
    {
        return await _db.Organizations
            .Where(o => o.IsActive)
            .ToListAsync();
    }

    public async Task<UserSession> GetOrCreateSessionAsync(long userId)
    {
        var session = await _db.UserSessions
            .FirstOrDefaultAsync(s => s.TelegramUserId == userId);

        if (session == null)
        {
            session = new UserSession { TelegramUserId = userId };
            _db.UserSessions.Add(session);
            await _db.SaveChangesAsync();
        }

        return session;
    }

    public async Task UpdateSessionAsync(long userId, string? category, string? step)
    {
        var session = await GetOrCreateSessionAsync(userId);
        session.LastCategory = category;
        session.LastStep = step;
        session.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
