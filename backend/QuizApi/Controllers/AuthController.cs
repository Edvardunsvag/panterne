using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using QuizApi.Dtos;
using QuizApi.Mappers;
using QuizApi.Services;
using System.Security.Claims;

namespace QuizApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IUserMapper _userMapper;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserService userService, IUserMapper userMapper, ILogger<AuthController> logger)
    {
        _userService = userService;
        _userMapper = userMapper;
        _logger = logger;
    }

    [HttpGet("google")]
    public IActionResult SignInWithGoogle([FromQuery] string? returnUrl = null)
    {
        // The OAuth middleware handles the callback at /signin-google (CallbackPath)
        // After processing, redirect to our controller action to handle the authenticated user
        var controllerCallbackUrl = Url.Action(nameof(GoogleCallback), "Auth", new { returnUrl }, Request.Scheme) ?? "/api/auth/google/callback";
        var properties = new AuthenticationProperties 
        { 
            RedirectUri = controllerCallbackUrl // This is where we go AFTER OAuth middleware processes /signin-google
        };
        return Challenge(properties, "Google");
    }

    [HttpGet("github")]
    public IActionResult SignInWithGitHub([FromQuery] string? returnUrl = null)
    {
        // The OAuth middleware handles the callback at /signin-github (CallbackPath)
        // After processing, redirect to our controller action to handle the authenticated user
        var controllerCallbackUrl = Url.Action(nameof(GitHubCallback), "Auth", new { returnUrl }, Request.Scheme) ?? "/api/auth/github/callback";
        
        // Store returnUrl in the authentication properties so we can retrieve it in the callback
        var properties = new AuthenticationProperties 
        { 
            RedirectUri = controllerCallbackUrl, // This is where we go AFTER OAuth middleware processes /signin-github
            Items = { { "returnUrl", returnUrl ?? "/" } },
            AllowRefresh = true
        };
        
        _logger.LogInformation("Initiating GitHub OAuth. Will redirect to controller callback: {CallbackUrl}", controllerCallbackUrl);
        return Challenge(properties, "GitHub");
    }

    [HttpGet("google/callback")]
    public async Task<IActionResult> GoogleCallback([FromQuery] string? returnUrl = null)
    {
        var result = await HttpContext.AuthenticateAsync("Google");
        if (!result.Succeeded)
        {
            _logger.LogWarning("Google authentication failed");
            return Redirect($"/auth/error?message=Authentication failed");
        }

        var claims = result.Principal?.Claims.ToList() ?? new List<Claim>();
        var googleId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value ?? "";
        var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? "";
        var picture = claims.FirstOrDefault(c => c.Type == "picture")?.Value ?? "";

        if (string.IsNullOrEmpty(googleId))
        {
            _logger.LogError("Google ID not found in claims");
            return Redirect($"/auth/error?message=Google ID not found");
        }

        var user = await _userService.GetOrCreateUserAsync(googleId: googleId, email: email, name: name, avatarUrl: picture, provider: "Google");

        await SignInUserAsync(user);

        var frontendUrl = returnUrl ?? "/";
        return Redirect(frontendUrl);
    }

    [HttpGet("github/callback")]
    public async Task<IActionResult> GitHubCallback([FromQuery] string? returnUrl = null)
    {
        _logger.LogInformation("GitHub callback received. Query string: {QueryString}", Request.QueryString);
        
        var result = await HttpContext.AuthenticateAsync("GitHub");
        if (!result.Succeeded)
        {
            _logger.LogWarning("GitHub authentication failed. Failure: {Failure}", result.Failure?.Message);
            if (result.Failure != null)
            {
                _logger.LogError(result.Failure, "GitHub authentication failure details");
            }
            return Redirect($"/auth/error?message=Authentication failed: {Uri.EscapeDataString(result.Failure?.Message ?? "Unknown error")}");
        }

        // Retrieve returnUrl from authentication properties if not in query string
        string? storedReturnUrl = null;
        if (result.Properties?.Items != null && result.Properties.Items.TryGetValue("returnUrl", out var returnUrlValue))
        {
            storedReturnUrl = returnUrlValue;
        }
        var finalReturnUrl = returnUrl ?? storedReturnUrl ?? "/";

        var claims = result.Principal?.Claims.ToList() ?? new List<Claim>();
        var githubId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value ?? "";
        var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? "";
        var avatarUrl = claims.FirstOrDefault(c => c.Type == "urn:github:avatar")?.Value ?? "";

        if (string.IsNullOrEmpty(githubId))
        {
            _logger.LogError("GitHub ID not found in claims");
            return Redirect($"/auth/error?message=GitHub ID not found");
        }

        var user = await _userService.GetOrCreateUserAsync(gitHubId: githubId, email: email, name: name, avatarUrl: avatarUrl, provider: "GitHub");

        await SignInUserAsync(user);

        return Redirect(finalReturnUrl);
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return Unauthorized();
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await _userService.GetUserByIdAsync(userId);
        if (user == null)
        {
            return Unauthorized();
        }

        var userDto = _userMapper.ToDto(user);
        return Ok(userDto);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { message = "Logged out successfully" });
    }

    private async Task SignInUserAsync(Models.User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name),
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);
    }
}
