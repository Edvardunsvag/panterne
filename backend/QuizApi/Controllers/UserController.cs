using Microsoft.AspNetCore.Mvc;
using QuizApi.Dtos;
using QuizApi.Mappers;
using QuizApi.Services;
using System.ComponentModel.DataAnnotations;

namespace QuizApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IUserMapper _userMapper;
    private readonly ILogger<UserController> _logger;

    public UserController(IUserService userService, IUserMapper userMapper, ILogger<UserController> logger)
    {
        _userService = userService;
        _userMapper = userMapper;
        _logger = logger;
    }

    [HttpPost("sync")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserDto>> SyncUser([FromBody] SyncUserDto syncUserDto)
    {
        if (string.IsNullOrWhiteSpace(syncUserDto.GitHubId))
        {
            return BadRequest("GitHub ID is required");
        }

        var user = await _userService.GetOrCreateUserAsync(
            gitHubId: syncUserDto.GitHubId,
            email: syncUserDto.Email,
            name: syncUserDto.Name,
            avatarUrl: syncUserDto.AvatarUrl,
            provider: "GitHub");

        var userDto = _userMapper.ToDto(user);
        return Ok(userDto);
    }

    [HttpGet("{gitHubId}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetUserByGitHubId([Required] string gitHubId)
    {
        var user = await _userService.GetUserByGitHubIdAsync(gitHubId);
        if (user == null)
        {
            return NotFound();
        }

        var userDto = _userMapper.ToDto(user);
        return Ok(userDto);
    }
} 