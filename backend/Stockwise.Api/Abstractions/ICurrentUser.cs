namespace Stockwise.Api.Abstractions;

public interface ICurrentUser
{
    string UserId { get; }
}