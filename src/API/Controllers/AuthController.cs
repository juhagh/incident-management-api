using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(IAuthService authService, ITokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequestDto request)
    {
        var user = authService.ValidateCredentials(request.Username, request.Password);
        if (user == null)
            return Unauthorized();

        return Ok(new { token = tokenService.GenerateToken(user) });
    }
}