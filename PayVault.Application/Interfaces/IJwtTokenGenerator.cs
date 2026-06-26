using PayVault.Domain.Entities;

namespace PayVault.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}