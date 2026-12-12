using Microsoft.AspNetCore.Identity;

namespace Stockwise.Api.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public ICollection<BusinessMember> BusinessMemberships { get; set; } = new List<BusinessMember>();
}