namespace Stockwise.Api.Exceptions;

public class InvalidCredentialsException : Exception
{
    public  InvalidCredentialsException(string message) : base(message)
    {
    }
}