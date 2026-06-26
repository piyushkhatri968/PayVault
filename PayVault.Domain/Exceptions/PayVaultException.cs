namespace PayVault.Domain.Exceptions;

public abstract class PayVaultException : Exception
{
    protected PayVaultException(string message) : base(message)
    {
        
    }
}