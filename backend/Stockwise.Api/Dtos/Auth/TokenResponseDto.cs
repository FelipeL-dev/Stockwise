namespace Stockwise.Api.Dtos.Auth;

public class TokenResponseDto
{
    public string AccessToken { get; set; }= null!;
    public DateTime ExpiresAt {get; set;}
}