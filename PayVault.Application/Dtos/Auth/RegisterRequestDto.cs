using System.ComponentModel.DataAnnotations;

namespace PayVault.Application.Dtos.Auth;

public class RegisterRequestDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required.")]
    [MaxLength(100, ErrorMessage = "Name must be within 100 characters.")]
    public string Name {get; set;} = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Email is required.")]
    [MaxLength(256, ErrorMessage = "Email must be within 256 characters.")]
    [EmailAddress(ErrorMessage = "Email address must be valid.")]
    public string Email {get; set;} = string.Empty;
    
    [Required(AllowEmptyStrings = false, ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
    public string Password {get; set;} = string.Empty;
}