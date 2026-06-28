namespace PayVault.Application.Dtos.Transfers;

public class TransferOptionsDto
{
    public List<AccountOptionDto> FromOptions { get; set; } = new();
    public List<AccountOptionDto> ToOptions { get; set; } = new();
}

public class AccountOptionDto
{
    public Guid Id { get; set; }
    public string? Label { get; set; } = string.Empty;   // what the dropdown shows
    public decimal? Balance { get; set; }                // only set for the user's own accounts
}
