using Stockwise.Api.Dtos.Auth;

namespace Stockwise.Api.Abstractions;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequestDto request);

    Task RegisterUserAndBusinessAsync(
        RegisterUserAndBusinessRequestDto request);
    
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
}