namespace Stockwise.Api.Exceptions;

public class AuthenticatedUserNotInBusinessException : Exception
{
    public  AuthenticatedUserNotInBusinessException(string message) : base(message)
    {
    }
}