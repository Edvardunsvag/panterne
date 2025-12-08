using QuizApi.Models;

namespace QuizApi.Services;

public interface IUserService
{
    Task<User> GetOrCreateUserAsync(string? gitHubId = null, string? googleId = null, string email = "", string name = "", string avatarUrl = "", string provider = "");
    Task<User?> GetUserByGitHubIdAsync(string gitHubId);
    Task<User?> GetUserByIdAsync(Guid userId);
    Task UpdateLastLoginAsync(Guid userId);
    Task<List<UserScore>> GetUserScoresAsync(Guid userId);
    Task<UserScore?> GetUserScoreAsync(Guid userId, string category);
    Task<List<UserScore>> GetLeaderboardAsync(string category, int limit = 10);
} 