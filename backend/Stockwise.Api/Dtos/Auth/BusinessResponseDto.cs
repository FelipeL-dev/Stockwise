using Stockwise.Api.Enums;

namespace Stockwise.Api.Dtos.Auth;

public class BusinessResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public BusinessRole Role { get; set; }
}