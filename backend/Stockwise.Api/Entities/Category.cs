
namespace Stockwise.Api.Entities;

public class Category
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public string? Description { get; set; }

    public int BusinessId { get; set; }

    public Business Business { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new HashSet<Product>();
}