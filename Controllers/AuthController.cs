using CurrencyConverter.Models.DTOs;
using CurrencyConverter.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(TokenService tokenService, ILogger<AuthController> logger)
    {
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!_tokenService.ValidateCredentials(request.Username, request.Password))
        {
            return Unauthorized(new ErrorResponse("Invalid credentials", 401));
        }

        var role = _tokenService.GetUserRole(request.Username);
        var token = _tokenService.GenerateToken(request.Username, role);

        _logger.LogInformation("User {Username} logged in successfully", request.Username);

        return Ok(new LoginResponse(token, request.Username, role));
    }
}
