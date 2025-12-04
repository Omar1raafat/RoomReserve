using RoomReserve.Contracts.Enums;
using System.ComponentModel.DataAnnotations;

namespace RoomReserve.Contracts.DTOs.Users
{
public class CreateUserDto
{
    [Required]
    public string FullName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

    public string? PhoneNumber { get; set; }
    [Required]
    public UserRole Role { get; set; }
}
}
