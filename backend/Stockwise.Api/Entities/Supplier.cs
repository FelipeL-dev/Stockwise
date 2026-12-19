namespace Stockwise.Api.Entities;

public class Supplier
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public int BusinessId { get; set; }

    public Business Business { get; set; } = null!;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}