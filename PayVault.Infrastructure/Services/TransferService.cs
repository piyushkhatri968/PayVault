using Microsoft.EntityFrameworkCore;
using PayVault.Application.Dtos;
using PayVault.Application.Dtos.Transfers;
using PayVault.Application.Interfaces;
using PayVault.Domain.Entities;
using PayVault.Domain.Exceptions;
using PayVault.Infrastructure.Persistence;

namespace PayVault.Infrastructure.Services;

public class TransferService : ITransferService
{
    private readonly PayVaultDbContext _dbContext;
    private const int MaxRetries = 3;
    public TransferService(PayVaultDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<TransferResultDto> TransferAsync(Guid senderUserId, TransferRequestDto request)
    {
        if (request.Amount <= 0)
        {
            throw new InvalidTransferException("Transfer amount must be greater than zero.");
        }

        if (request.FromAccountId == request.ToAccountId)
        {
            throw new InvalidTransferException("Cannot transfer to the same account");
        }

        for (var attempt = 1; ; attempt++)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var fromAccount = await _dbContext.Accounts.FirstOrDefaultAsync(u => u.Id == request.FromAccountId);
                var toAccount = await _dbContext.Accounts.FirstOrDefaultAsync(u => u.Id == request.ToAccountId);
                if (fromAccount is null)
                {
                    throw new AccountNotFoundException("Source account not found.");
                }
                if (toAccount is null)
                {
                    throw new AccountNotFoundException("Destination account not found.");
                }
                if (fromAccount.UserId != senderUserId)
                {
                    throw new InvalidTransferException("You can only transfer from your own account.");
                }
                if (fromAccount.Currency != toAccount.Currency)
                {
                    throw new InvalidTransferException("Cannot transfer between accounts of different currencies.");
                }
                if (fromAccount.Balance < request.Amount)
                {
                    throw new InsufficientFundsException("Insufficient funds for this transfer.");
                }

                var transactionId = Guid.NewGuid();
                var now = DateTimeOffset.UtcNow;

                fromAccount.Balance -= request.Amount;
                fromAccount.CreatedOn = now;
                fromAccount.UpdatedOn = now;

                toAccount.Balance += request.Amount;
                toAccount.CreatedOn = now;
                toAccount.UpdatedOn = now;

                var debitEntry = new LedgerEntry
                {
                    Id = Guid.NewGuid(),
                    AccountId = fromAccount.Id,
                    TransactionId = transactionId,
                    Amount = -request.Amount,
                    Description = request.Description ?? "Transfered",
                    CreatedOn = now,
                };

                var creditEntry = new LedgerEntry
                {
                    Id = Guid.NewGuid(),
                    AccountId = toAccount.Id,
                    TransactionId = transactionId,
                    Amount = request.Amount,
                    Description = request.Description ?? "Recieved",
                    CreatedOn = now,
                };

                _dbContext.LedgerEntries.Add(debitEntry);
                _dbContext.LedgerEntries.Add(creditEntry);

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return new TransferResultDto
                {
                    Amount = request.Amount,
                    TransactionId = transactionId,
                    FromAccountId = fromAccount.Id,
                    ToAccountId = toAccount.Id,
                    FromAccountNewBalance = fromAccount.Balance,
                    CompletedOn = now
                };
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();

                if (attempt >= MaxRetries)
                {
                    throw new InvalidTransferException("The transfer could not be completed due to high activity. Please try again.");
                }

                foreach (var entry in _dbContext.ChangeTracker.Entries().ToList())
                    entry.State = EntityState.Detached;
            }
        }
    }

    public async Task<TransferOptionsDto> TransferOptions(Guid userId)
    {
        var fromOptions = await _dbContext.Accounts.Where(a => a.UserId == userId).Select(a => new AccountOptionDto
        {
            Id = a.Id,
            Balance = a.Balance,
            Label = a.Currency + " account",
        }).ToListAsync();

        var toOptions = await _dbContext.Accounts.Where(a => a.UserId != userId).Select(a => new AccountOptionDto
        {
            Id = a.Id,
            Balance = a.Balance,
            Label = a.Currency + " account"
        }).ToListAsync();

        return new TransferOptionsDto
        {
            FromOptions = fromOptions,
            ToOptions = toOptions
        };
    }
}