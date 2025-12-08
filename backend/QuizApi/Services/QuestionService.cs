using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QuizApi.Data;
using QuizApi.Models;

namespace QuizApi.Services;

public interface IQuestionService
{
    Task<List<Question>> GenerateAndStoreAsync(string category, int count, string language = "en");
    Task<List<Question>> GetRecentByCategoryAsync(string category, int count = 10, string language = "en");
}

public class QuestionService : IQuestionService
{
    private readonly QuizDbContext _db;
    private readonly IOpenAIService _openAI;
    private readonly ILogger<QuestionService> _logger;

    public QuestionService(QuizDbContext db, IOpenAIService openAI, ILogger<QuestionService> logger)
    {
        _db = db;
        _openAI = openAI;
        _logger = logger;
    }

    public async Task<List<Question>> GenerateAndStoreAsync(string category, int count, string language = "en")
    {
        var existingQuestions = await _db.Questions
            .Where(q => q.Language == language)
            .Select(q => q.QuestionText)
            .ToListAsync();

        var questionsFromOpenAI = await _openAI.GenerateQuestionsAsync(category, count, existingQuestions, language);

        var entities = new List<Question>();

        foreach (var dto in questionsFromOpenAI)
        {
            var options = dto.Options?.Where(o => !string.IsNullOrWhiteSpace(o)).ToList() ?? new List<string>();
            var correctIndex = dto.CorrectIndex;
        

            var entity = new Question
            {
                Id = Guid.NewGuid(),
                QuestionText = dto.Question,
                Options = options,
                CorrectIndex = correctIndex,
                Source = dto.Source,
                Category = category,
                Language = language,
                GeneratedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                QuestionHash = ComputeHash(dto.Question + "|" + string.Join("|", options) + "|" + language)
            };

            entities.Add(entity);
        }

        // Optional: de-duplicate by hash against DB
        var existingHashes = await _db.Questions
            .Where(q => entities.Select(e => e.QuestionHash).Contains(q.QuestionHash))
            .Select(q => q.QuestionHash)
            .ToListAsync();

        var newEntities = entities.Where(e => !existingHashes.Contains(e.QuestionHash)).ToList();

        _db.Questions.AddRange(newEntities);
        await _db.SaveChangesAsync();

        return newEntities;
    }

    public async Task<List<Question>> GetRecentByCategoryAsync(string category, int count = 10, string language = "en")
    {
        ArgumentNullException.ThrowIfNull(category);

        if (count <= 0) count = 10;

        var questions = await _db.Questions
            .AsNoTracking()
            .Where(q => q.Category == category && q.Language == language)
            .OrderByDescending(q => q.CreatedAt)
            .Take(count)
            .ToListAsync();

        // If no questions exist for this language, generate them on-demand
        if (questions.Count == 0 && count > 0)
        {
            _logger.LogInformation("No questions found for category {Category} in language {Language}, generating on-demand", category, language);
            var generatedQuestions = await GenerateAndStoreAsync(category, count, language);
            return generatedQuestions;
        }

        return questions;
    }

    private static string ComputeHash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}