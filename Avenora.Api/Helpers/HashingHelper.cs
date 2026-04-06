using System.Security.Cryptography;
using System.Text;

namespace Avenora.Api.Helpers;

public static class HashingHelper
{
    // Şifrəni qarışdırıb Hash və Salt yaradır
    public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using var hmac = new HMACSHA512();
        passwordSalt = hmac.Key;
        passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    // Daxil edilən şifrənin bazadakı ilə eyni olduğunu yoxlayır
    public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
    {
        using var hmac = new HMACSHA512(passwordSalt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computedHash.SequenceEqual(passwordHash);
    }
}