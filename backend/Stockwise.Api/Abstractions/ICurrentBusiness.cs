namespace Stockwise.Api.Abstractions;

public interface ICurrentBusiness
{
    Task<int> GetBusinessIdAsync();
}