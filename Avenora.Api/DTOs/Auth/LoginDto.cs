namespace Avenora.Api.DTOs.Auth;

public class LoginDto
{
    public required string Email { get; set; }
    public required string Password { get; set; } // Adın DƏQİQ belə olduğuna əmin ol
    public string Role { get; set; } = string.Empty;

    // Byte array-lər üçün:
    public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
    public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();
}