namespace Avenora.Api.DTOs.Auth;

public class RegisterDto
{
    public int Id { get; set; }

    // "required" açar sözünü əlavə et:

    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; } 

    // string.Empty ilə başlat:
    public string Role { get; set; } = string.Empty;

    // Byte array-lər üçün:
    public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
    public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();
}