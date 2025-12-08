using Microsoft.EntityFrameworkCore;
using QuizApi.Data;
using QuizApi.Models;

namespace QuizApi.Services;

public class UserService : IUserService
{
    private readonly QuizDbContext _context;
    private readonly ILogger<UserService> _logger;

    public UserService(QuizDbContext context, ILogger<UserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<User> GetOrCreateUserAsync(string? gitHubId = null, string? googleId = null, string email = "", string name = "", string avatarUrl = "", string provider = "")
    {
        User? user = null;

        // Try to find by provider-specific ID
        if (!string.IsNullOrEmpty(gitHubId))
        {
            user = await _context.Users.FirstOrDefaultAsync(u => u.GitHubId == gitHubId);
        }
        else if (!string.IsNullOrEmpty(googleId))
        {
            user = await _context.Users.FirstOrDefaultAsync(u => u.GoogleId == googleId);
        }

        // If not found by provider ID, try to find by email
        if (user == null && !string.IsNullOrEmpty(email))
        {
            user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            
            // If found by email, update the provider ID
            if (user != null)
            {
                if (provider == "GitHub" && !string.IsNullOrEmpty(gitHubId))
                {
                    user.GitHubId = gitHubId;
                }
                else if (provider == "Google" && !string.IsNullOrEmpty(googleId))
                {
                    user.GoogleId = googleId;
                }
                
                user.Name = name;
                user.AvatarUrl = avatarUrl;
                user.LastLoginAt = DateTime.UtcNow;
                
                await _context.SaveChangesAsync();
                _logger.LogInformation("Updated existing user with {Provider} ID: {Id}", provider, gitHubId ?? googleId);
                return user;
            }
        }
        
        if (user == null)
        {
            // Create new user
            user = new User
            {
                Id = Guid.NewGuid(),
                GitHubId = gitHubId,
                GoogleId = googleId,
                Email = email,
                Name = name,
                AvatarUrl = avatarUrl,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Created new user with {Provider} ID: {Id}", provider, gitHubId ?? googleId);
        }
        else
        {
            // Update user info in case it changed
            user.Email = email;
            user.Name = name;
            user.AvatarUrl = avatarUrl;
            user.LastLoginAt = DateTime.UtcNow;
            
            // Update provider ID if not set
            if (provider == "GitHub" && string.IsNullOrEmpty(user.GitHubId) && !string.IsNullOrEmpty(gitHubId))
            {
                user.GitHubId = gitHubId;
            }
            else if (provider == "Google" && string.IsNullOrEmpty(user.GoogleId) && !string.IsNullOrEmpty(googleId))
            {
                user.GoogleId = googleId;
            }
            
            await _context.SaveChangesAsync();
        }

        return user;
    }

    public async Task<User?> GetUserByGitHubIdAsync(string gitHubId)
    {
        return await _context.Users
            .Include(u => u.UserScores)
            .FirstOrDefaultAsync(u => u.GitHubId == gitHubId);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId)
    {
        return await _context.Users
            .Include(u => u.UserScores)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task UpdateLastLoginAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<UserScore>> GetUserScoresAsync(Guid userId)
    {
        return await _context.UserScores
            .Where(us => us.UserId == userId)
            .OrderByDescending(us => us.TotalScore)
            .ToListAsync();
    }

    public async Task<UserScore?> GetUserScoreAsync(Guid userId, string category)
    {
        return await _context.UserScores
            .FirstOrDefaultAsync(us => us.UserId == userId && us.Category == category);
    }

    public async Task<List<UserScore>> GetLeaderboardAsync(string category, int limit = 10)
    {
        return await _context.UserScores
            .Include(us => us.User)
            .Where(us => us.Category == category)
            .OrderByDescending(us => us.TotalScore)
            .ThenByDescending(us => us.AccuracyPercentage)
            .Take(limit)
            .ToListAsync();
    }
} 