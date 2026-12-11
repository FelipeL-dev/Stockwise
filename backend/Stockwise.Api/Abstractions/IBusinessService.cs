using Stockwise.Api.Dtos.Auth;

namespace Stockwise.Api.Abstractions;

public interface IBusinessService
{
    Task CreateBusinessAsync(RegisterBusinessRequestDto request);
}