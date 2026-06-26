using System.ComponentModel.DataAnnotations;

namespace PayVault.Application.Dtos.Accounts;

public class CreateAccountRequestDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Currency is required.")]
    [MaxLength(3, ErrorMessage = "Currency must be within 3 characters.")]
    [MinLength(3, ErrorMessage = "Currency must be at least 3 characters long.")]
    public string Currency { get; set; } = "PKR";
}