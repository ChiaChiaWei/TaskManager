using Microsoft.AspNetCore.Mvc;
using TaskManager.Core.Exceptions;
using TaskManager.Core.Interfaces;
using TaskManager.Core.Models;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController: ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!_authService.ValidateCredentials(request.Username, request.Password))
        {
            throw new UnauthorizedException("Invalid username or password.");
        }
        
        var token = _authService.GenerateToken(request.Username);
        var response = new AuthResponse
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        return Ok(response);
    }
}
