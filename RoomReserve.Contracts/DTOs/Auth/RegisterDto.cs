using System.ComponentModel.DataAnnotations;

namespace RoomReserve.Contracts.DTOs.Auth
{

public class RegisterDto
{
    [Required]
    public string FullName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public string? PhoneNumber { get; set; }

    [Required]
    [MinLength(6)]
    public string Password { get; set; }
}
}
