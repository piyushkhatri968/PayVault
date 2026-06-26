namespace PayVault.Domain.Exceptions;

public class EmailAlreadyExistsException : PayVaultException
{
    public EmailAlreadyExistsException(string message) : base(message) { }
}