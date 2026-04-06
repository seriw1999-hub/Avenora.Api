using System.ComponentModel.DataAnnotations;

namespace Avenora.Api.Models;

public class Booking
{
    public int Id { get; set; }

    public required string FullName { get; set; }
    public required string Email { get; set; }
    public string Role { get; set; } = string.Empty;

    public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
    public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();
}