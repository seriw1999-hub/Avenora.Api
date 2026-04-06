using Avenora.Api.Data.Context;
using Avenora.Api.DTOs.Auth;
using Avenora.Api.Helpers;
using Avenora.Api.Models;
using Avenora.Api.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Avenora.Api.Services.Concrete;

public class AuthManager : IAuthService
{
    private readonly AppDbContext _context;

    public AuthManager(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User> Register(RegisterDto registerDto)
    {
        byte[] passwordHash, passwordSalt;
        // Şifrəni qarışdırırıq
        HashingHelper.CreatePasswordHash(registerDto.Password, out passwordHash, out passwordSalt);

        var user = new User
        {
            FullName = registerDto.FullName,
            Email = registerDto.Email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            Role = "User"
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    // Services/Concrete/AuthManager.cs
    public async Task<User?> Login(LoginDto loginDto) // User yanına ? qoy
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == loginDto.Email);
 
        // 2. İstifadəçi tapılmasa null qaytar
        if (user == null) return null;

        // 3. Şifrəni yoxlayırıq
        if (!HashingHelper.VerifyPasswordHash(loginDto.Password, user.PasswordHash, user.PasswordSalt))
            return null;

        // 4. Hər şey qaydasındadırsa, istifadəçini qaytar
        return user;
    }

    public async Task<bool> UserExists(string email)
    {
        return await _context.Users.AnyAsync(x => x.Email == email);
    }
}