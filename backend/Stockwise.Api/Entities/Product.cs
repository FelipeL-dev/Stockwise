namespace Stockwise.Api.Entities;

public class Product
{
    public int Id  { get; set; }
    
    public required string Name { get; set; }
    
    public string? Description { get; set; }
    
    public required string Sku { get; set; }
    
    public decimal Price { get; set; }
    
    public int Quantity { get; set; }
    
    public int CategoryId { get; set; }
    
    public Category Category { get; set; } = null!;
    
    public int BusinessId { get; set; }

    public Business Business { get; set; } = null!;
    
    public ICollection<StockMovement> StockMovements { get; set; } = new HashSet<StockMovement>();
    
    public int? SupplierId { get; set; }
    
    public Supplier? Supplier { get; set; }
}