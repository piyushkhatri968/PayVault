using Microsoft.EntityFrameworkCore;
using PayVault.Application.Dtos.Accounts;
using PayVault.Application.Interfaces;
using PayVault.Domain.Entities;
using PayVault.Domain.Exceptions;
using PayVault.Infrastructure.Persistence;

namespace PayVault.Infrastructure.Services;

public class AccountService : IAccountService
{
    private readonly PayVaultDbContext _dbContext;
    public AccountService(PayVaultDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<AccountResponseDto> CreateAsync(Guid userId, CreateAccountRequestDto request)
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Balance = 0,
            Currency = request.Currency.ToUpperInvariant(),
            CreatedOn = DateTimeOffset.UtcNow,
            UpdatedOn = null,
        };

        _dbContext.Accounts.Add(account);
        await _dbContext.SaveChangesAsync();

        return new AccountResponseDto
        {
            Id = account.Id,
            Balance = account.Balance,
            Currency = account.Currency,
            CreatedOn = account.CreatedOn
        };
    }

    public async Task<List<AccountResponseDto>> GetMyAccounts(Guid userId)
    {
        return await _dbContext.Accounts.Where(a => a.UserId == userId).Select(a => new AccountResponseDto
        {
            Id = a.Id,
            Balance = a.Balance,
            Currency = a.Currency,
            CreatedOn = a.CreatedOn,
        }).ToListAsync();
    }
}