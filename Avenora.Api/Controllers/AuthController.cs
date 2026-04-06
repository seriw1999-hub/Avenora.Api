using Avenora.Api.DTOs.Auth;
using Avenora.Api.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Avenora.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        if (await _authService.UserExists(registerDto.Email))
            return BadRequest("Bu email artıq istifadə olunur.");

        var createdUser = await _authService.Register(registerDto);
        return StatusCode(201); // Created
    }

    // Controllers/AuthController.cs
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var user = await _authService.Login(loginDto);

        if (user == null) return Unauthorized();

        // Giriş uğurludursa, istifadəçinin adını və emailini qaytaraq
        return Ok(new
        {
            message = "Giriş uğurludur",
            userName = user.FullName,
            email = user.Email,
            role = user.Role
        });
    }
    }   