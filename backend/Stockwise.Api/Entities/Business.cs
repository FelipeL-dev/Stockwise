namespace Stockwise.Api.Entities;

public class Business
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BusinessMember> BusinessMembers { get; set; } = new List<BusinessMember>();
    
    public ICollection<Product> Products { get; set; } = new List<Product>();
    
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    
    public ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}