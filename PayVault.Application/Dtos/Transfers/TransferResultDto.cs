namespace PayVault.Application.Dtos.Transfers;

public class TransferResultDto
{
    public Guid TransactionId { get; set; }
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public decimal FromAccountNewBalance { get; set; }
    public DateTimeOffset CompletedOn { get; set; }
}
