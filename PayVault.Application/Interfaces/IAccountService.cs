using PayVault.Application.Dtos.Accounts;

namespace PayVault.Application.Interfaces;

public interface IAccountService
{
    Task<AccountResponseDto> CreateAsync(Guid userId, CreateAccountRequestDto request);
    Task<List<AccountResponseDto>> GetMyAccounts(Guid userId);

}