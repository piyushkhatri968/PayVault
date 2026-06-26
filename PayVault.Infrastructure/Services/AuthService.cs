using Microsoft.EntityFrameworkCore;
using PayVault.Application.Dtos.Auth;
using PayVault.Application.Interfaces;
using PayVault.Domain.Entities;
using PayVault.Domain.Exceptions;
using PayVault.Infrastructure.Persistence;

namespace PayVault.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly PayVaultDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    public AuthService(PayVaultDbContext dbContext, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var emailExists = await _dbContext.Users.AnyAsync(u => u.Email == request.Email);
        if (emailExists)
        {
            throw new EmailAlreadyExistsException("A user with this email already exists.");
        }

        var hashedPassword = _passwordHasher.Hash(request.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            PasswordHash = hashedPassword,
            CreatedOn = DateTimeOffset.UtcNow,
            UpdatedOn = null
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        var token =_jwtTokenGenerator.GenerateToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Token = token
        };
    }
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

        if(user == null)
        {
            throw new InvalidCredentialsException("The email or password you entered is incorrect.");
        }

        var verifyPassword = _passwordHasher.Verify(request.Password, user.PasswordHash);

        if (!verifyPassword)
        {
            throw new InvalidCredentialsException("The email or password you entered is incorrect.");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Token = token
        };
    }
}