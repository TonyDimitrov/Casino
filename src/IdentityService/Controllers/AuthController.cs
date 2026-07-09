using Microsoft.AspNetCore.Mvc;
using IdentityService.Features.Auth;

namespace IdentityService.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly CommandDispatcher _dispatcher;

    public AuthController(CommandDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { error = "username and password are required" });

        var command = new RegisterCommand(dto.Username, dto.Password);
        var created = await _dispatcher.Send<RegisterCommand, bool>(command);
        if (!created)
            return Conflict(new { error = "user already exists" });

        return Created($"/users/{dto.Username}", new { username = dto.Username });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var command = new LoginCommand(dto.Username, dto.Password);
        var auth = await _dispatcher.Send<LoginCommand, AuthResult?>(command);
        if (auth is null)
            return Unauthorized();

        return Ok(auth);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            return BadRequest(new { error = "refreshToken is required" });

        var command = new RefreshCommand(dto.RefreshToken);
        var auth = await _dispatcher.Send<RefreshCommand, AuthResult?>(command);
        if (auth is null)
            return Unauthorized();

        return Ok(auth);
    }
}