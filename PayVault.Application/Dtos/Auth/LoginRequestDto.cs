using System.ComponentModel.DataAnnotations;

namespace PayVault.Application.Dtos.Auth;

public class LoginRequestDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Email is required.")]
    [MaxLength(256, ErrorMessage = "Email must be within 256 characters.")]
    [EmailAddress(ErrorMessage = "Email address must be valid.")]
    public string Email { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
    public string Password { get; set; } = string.Empty;
}