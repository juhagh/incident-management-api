using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Infrastructure.Auth;

public sealed class DemoUser
{
    [Required]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    public string Password { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Role is required.")]
    [AllowedValues(UserRole.Admin, UserRole.Operator)]
    public string Role { get; set; } = string.Empty;
}