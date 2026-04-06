using Avenora.Api.DTOs.Auth;
using Avenora.Api.Models;

namespace Avenora.Api.Services.Abstract;

// Services/Abstract/IAuthService.cs
public interface IAuthService
{
    Task<User> Register(RegisterDto registerDto);
    Task<User> Login(LoginDto loginDto); // Geri dönüş tipi Task<User> olsun
    Task<bool> UserExists(string email);
}