namespace PayVault.Application.Dtos.Accounts;

public class AccountResponseDto
{
    public Guid Id { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public DateTimeOffset CreatedOn { get; set; }
}