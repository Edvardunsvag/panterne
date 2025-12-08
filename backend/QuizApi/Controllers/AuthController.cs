using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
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
        var redirectUrl = Url.Action(nameof(GoogleCallback), "Auth", new { returnUrl }, Request.Scheme) ?? "/";
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
        return Challenge(properties, "Google");
    }

    [HttpGet("github")]
    public IActionResult SignInWithGitHub([FromQuery] string? returnUrl = null)
    {
        var redirectUrl = Url.Action(nameof(GitHubCallback), "Auth", new { returnUrl }, Request.Scheme) ?? "/";
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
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
        var result = await HttpContext.AuthenticateAsync("GitHub");
        if (!result.Succeeded)
        {
            _logger.LogWarning("GitHub authentication failed");
            return Redirect($"/auth/error?message=Authentication failed");
        }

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

        var frontendUrl = returnUrl ?? "/";
        return Redirect(frontendUrl);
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
