using QuizApi.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using System.IO;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add local configuration file
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Log connection string for debugging
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var maskedConnectionString = connectionString?.Replace("Password=", "Password=***").Replace("User ID=", "User ID=***");
builder.Services.AddLogging(logging => logging.AddConsole());
var logger = builder.Services.BuildServiceProvider().GetRequiredService<ILogger<Program>>();
logger.LogInformation("DefaultConnection: {ConnectionString}", maskedConnectionString);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddHangfireServices(builder.Configuration);

// Configure Data Protection for cookie encryption (required for OAuth state)
// Always persist keys to ensure correlation cookies can be validated after redirects
// Use a local directory that's guaranteed to exist and be writable
var dataProtectionKeysPath = builder.Environment.IsDevelopment()
    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QuizApi", "DataProtection-Keys")
    : Path.Combine(Path.GetTempPath(), "QuizApi", "DataProtection-Keys");

if (!Directory.Exists(dataProtectionKeysPath))
{
    Directory.CreateDirectory(dataProtectionKeysPath);
}

builder.Services.AddDataProtection()
    .SetApplicationName("QuizApi")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
    .SetDefaultKeyLifetime(TimeSpan.FromDays(90)); // Keys valid for 90 days

logger.LogInformation("Data Protection keys stored at: {KeysPath}", dataProtectionKeysPath);

// Configure authentication
var authBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.Cookie.Name = "quiz.auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
});

// Add Google OAuth only if credentials are provided
var googleClientId = builder.Configuration["OAuth:Google:ClientId"];
var googleClientSecret = builder.Configuration["OAuth:Google:ClientSecret"];
if (!string.IsNullOrEmpty(googleClientId) && !string.IsNullOrEmpty(googleClientSecret))
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        // CallbackPath is handled by OAuth middleware - must match what's registered in Google
        // This is different from the controller route to avoid conflicts
        options.CallbackPath = "/signin-google";
    });
    logger.LogInformation("Google OAuth configured");
}
else
{
    logger.LogWarning("Google OAuth not configured - ClientId or ClientSecret missing");
}

// Add GitHub OAuth only if credentials are provided
var githubClientId = builder.Configuration["OAuth:GitHub:ClientId"];
var githubClientSecret = builder.Configuration["OAuth:GitHub:ClientSecret"];
if (!string.IsNullOrEmpty(githubClientId) && !string.IsNullOrEmpty(githubClientSecret))
{
    authBuilder.AddGitHub(options =>
    {
        options.ClientId = githubClientId;
        options.ClientSecret = githubClientSecret;
        // CallbackPath is handled by OAuth middleware - must match what's registered in GitHub
        // This is different from the controller route to avoid conflicts
        options.CallbackPath = "/signin-github";
        options.Scope.Add("user:email");
        
        // Configure cookie settings for OAuth state to work with CORS
        // The correlation cookie stores the OAuth state and must be accessible when GitHub redirects back
        // Use Lax SameSite to allow the cookie to be sent when GitHub redirects back to the same site
        options.CorrelationCookie.SameSite = SameSiteMode.Lax;
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.CorrelationCookie.HttpOnly = true;
    });
    logger.LogInformation("GitHub OAuth configured");
}
else
{
    logger.LogWarning("GitHub OAuth not configured - ClientId or ClientSecret missing");
}

// Add CORS with environment-specific configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            // In development, allow localhost origins with credentials
            policy.WithOrigins("http://localhost:3000", "http://localhost:3001", "http://localhost:5000")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
        else
        {
            // In production, get allowed origins from configuration
            var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() 
                ?? new[] { "https://quiz-frontend.calmdune-d3929ee9.norwayeast.azurecontainerapps.io" };
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Important for cookies
        }
    });
});

var app = builder.Build();

// Setup database with better error handling
try
{
    await app.SetupDatabaseAsync();
}
catch (Exception ex)
{
    logger.LogError(ex, "Failed to setup database. Application will continue but database operations may fail.");
    // Don't throw here to allow the app to start even if DB setup fails
}

// Configure the HTTP request pipeline
app.ConfigureSwagger();

// Use CORS early in the pipeline
app.UseCors("AllowAll");

// Log correlation cookies for debugging (development only)
if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments("/api/auth/github"))
        {
            var correlationCookies = context.Request.Cookies.Where(c => c.Key.StartsWith(".AspNetCore.Correlation")).ToList();
            if (correlationCookies.Any())
            {
                var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogInformation("Correlation cookies found: {Count}", correlationCookies.Count);
                foreach (var cookie in correlationCookies)
                {
                    logger.LogInformation("Correlation cookie: {Key} = {Value}", cookie.Key, cookie.Value?.Substring(0, Math.Min(50, cookie.Value?.Length ?? 0)));
                }
            }
        }
        await next();
    });
}

// Authentication & Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.ConfigureMiddleware();
app.MapControllers();
app.ConfigureHangfire();

app.Run(); 