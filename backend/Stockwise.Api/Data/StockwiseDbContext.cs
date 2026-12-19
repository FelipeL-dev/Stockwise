
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Entities;

namespace Stockwise.Api.Data;

public class StockwiseDbContext : IdentityDbContext<ApplicationUser>
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ApplicationUser configuration
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);
        });

        // Business configuration
        modelBuilder.Entity<Business>(entity =>
        {
            entity.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(150);
        });

        // BusinessMember configuration
        modelBuilder.Entity<BusinessMember>(entity =>
        {
            entity.HasIndex(bm => new { bm.UserId, bm.BusinessId })
                .IsUnique();

            entity.HasOne(bm => bm.User)
                .WithMany(u => u.BusinessMemberships)
                .HasForeignKey(bm => bm.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(bm => bm.Business)
                .WithMany(b => b.BusinessMembers)
                .HasForeignKey(bm => bm.BusinessId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasAlternateKey(c => new { c.Id, c.BusinessId });

            entity.HasOne(c => c.Business)
                .WithMany(b => b.Categories)
                .HasForeignKey(c => c.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(p => new { p.BusinessId, p.Sku })
                .IsUnique();

            entity.Property(p => p.Price)
                .HasPrecision(12, 2);

            entity.HasOne(p => p.Business)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => new { p.CategoryId, p.BusinessId })
                .HasPrincipalKey(c => new { c.Id, c.BusinessId })
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => new { p.SupplierId, p.BusinessId })
                .HasPrincipalKey(s => new { s.Id, s.BusinessId })
                .OnDelete(DeleteBehavior.Restrict);
        });

        // StockMovement configuration
        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasOne(sm => sm.Product)
                .WithMany(p => p.StockMovements)
                .HasForeignKey(sm => sm.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            
            
        });
        
        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasAlternateKey(s => new { s.Id, s.BusinessId });

            entity.HasOne(s => s.Business)
                .WithMany(b => b.Suppliers)
                .HasForeignKey(s => s.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public DbSet<Supplier> Suppliers { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<StockMovement> StockMovements { get; set; } = null!;
    public DbSet<Business> Businesses { get; set; } = null!;
    public DbSet<BusinessMember> BusinessMembers { get; set; } = null!;

    public StockwiseDbContext(DbContextOptions<StockwiseDbContext> options)
        : base(options)
    {
    }
}
