using Stockwise.Api.Dtos.Auth;

namespace Stockwise.Api.Abstractions;

public interface IBusinessService
{
    Task<TokenResponseDto> CreateBusinessAsync(RegisterBusinessRequestDto request);

    Task<TokenResponseDto> SelectBusinessAsync(BusinessSelectRequestDto request);

    Task<ICollection<BusinessResponseDto>> GetUserBusiness();

}