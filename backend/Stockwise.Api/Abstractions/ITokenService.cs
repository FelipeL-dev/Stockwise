using Stockwise.Api.Dtos.Auth;
using Stockwise.Api.Entities;

namespace Stockwise.Api.Abstractions;

public interface ITokenService
{
    TokenResponseDto GenerateAccessToken(
        ApplicationUser user,
        int? businessId = null);
}