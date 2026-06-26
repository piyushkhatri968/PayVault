namespace PayVault.Domain.Exceptions;

public class InvalidTransferException : PayVaultException
{
    public InvalidTransferException(string message) : base(message)
    {
        
    }
}