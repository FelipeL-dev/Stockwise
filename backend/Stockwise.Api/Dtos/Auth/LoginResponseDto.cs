namespace Stockwise.Api.Dtos.Auth;

public class LoginResponseDto
{
    public string AccessToken;
    public DateTime ExpiresAt = DateTime.UtcNow + TimeSpan.FromMinutes(30);
}