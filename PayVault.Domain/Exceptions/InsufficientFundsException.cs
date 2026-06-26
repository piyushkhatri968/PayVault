namespace PayVault.Domain.Exceptions;

public class InsufficientFundsException : PayVaultException
{
    public InsufficientFundsException(string message) : base(message)
    {
        
    }
}