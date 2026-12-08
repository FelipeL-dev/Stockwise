using Stockwise.Api.Enums;

namespace Stockwise.Api.Entities;

public class BusinessMember
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public int BusinessId { get; set; }

    public BusinessRole Role { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public Business Business { get; set; } = null!;
}