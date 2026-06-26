namespace PayVault.Domain.Exceptions;

public class InvalidCredentialsException : PayVaultException
{
    public InvalidCredentialsException(string message) : base(message) { }
}