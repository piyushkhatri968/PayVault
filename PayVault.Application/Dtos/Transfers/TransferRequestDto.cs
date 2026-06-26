using System.ComponentModel.DataAnnotations;

namespace PayVault.Application.Dtos.Transfers;

public class TransferRequestDto
{
    [Required]
    public Guid FromAccountId { get; set; }

    [Required]
    public Guid ToAccountId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater then zero.")]
    public decimal Amount { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }
}