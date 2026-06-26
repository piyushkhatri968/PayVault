namespace PayVault.Domain.Exceptions;

public class AccountNotFoundException : PayVaultException
{
    public AccountNotFoundException(string message) : base(message)
    {
        
    }
}