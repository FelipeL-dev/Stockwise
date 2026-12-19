
using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Exceptions;
using Stockwise.Api.Services;

namespace Stockwise.Tests.Services;

[TestFixture]
public class SupplierServiceTests
{
    private StockwiseDbContext _context = null!;
    private SupplierService _service = null!;
    private ICurrentBusiness _currentBusiness = null!;

    private const int BusinessId = 1;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<StockwiseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new StockwiseDbContext(options);
        _currentBusiness = new FakeCurrentBusiness(BusinessId);
        _service = new SupplierService(_context, _currentBusiness);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task CreateAsync_ShouldCreateSupplier()
    {
        var request = new SupplierRequestDto
        {
            Name = "Supplier A",
            Email = "supplier@example.com",
            Phone = "123456789",
            Address = "Street A"
        };

        var result = await _service.CreateAsync(request);

        Assert.That(result.Id, Is.GreaterThan(0));
        Assert.That(result.Name, Is.EqualTo(request.Name));
        Assert.That(result.Email, Is.EqualTo(request.Email));
        Assert.That(result.Phone, Is.EqualTo(request.Phone));
        Assert.That(result.Address, Is.EqualTo(request.Address));

        var supplier = await _context.Suppliers.FindAsync(result.Id);

        Assert.That(supplier, Is.Not.Null);
        Assert.That(supplier!.BusinessId, Is.EqualTo(BusinessId));
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnSupplier()
    {
        var supplier = new Supplier
        {
            Name = "Supplier A",
            BusinessId = BusinessId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        var result = await _service.GetByIdAsync(supplier.Id);

        Assert.That(result.Id, Is.EqualTo(supplier.Id));
        Assert.That(result.Name, Is.EqualTo(supplier.Name));
    }

    [Test]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenSupplierDoesNotExist()
    {
        Assert.ThrowsAsync<NotFoundException>(
            async () => await _service.GetByIdAsync(999));
    }

    [Test]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenSupplierBelongsToAnotherBusiness()
    {
        var supplier = new Supplier
        {
            Name = "Supplier A",
            BusinessId = 2
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _service.GetByIdAsync(supplier.Id));
    }

    [Test]
    public async Task GetAllAsync_ShouldReturnOnlyCurrentBusinessSuppliers()
    {
        _context.Suppliers.AddRange(
            new Supplier { Name = "Supplier A", BusinessId = BusinessId },
            new Supplier { Name = "Supplier B", BusinessId = BusinessId },
            new Supplier { Name = "Supplier C", BusinessId = 2 }
        );

        await _context.SaveChangesAsync();

        var result = await _service.GetAllAsync();

        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result.Select(s => s.Name),
            Is.EquivalentTo(new[] { "Supplier A", "Supplier B" }));
    }

    [Test]
    public async Task UpdateAsync_ShouldUpdateSupplier()
    {
        var supplier = new Supplier
        {
            Name = "Old Name",
            Email = "old@example.com",
            BusinessId = BusinessId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        var request = new SupplierRequestDto
        {
            Name = "New Name",
            Email = "new@example.com",
            Phone = "987654321",
            Address = "New Address"
        };

        var result = await _service.UpdateAsync(supplier.Id, request);

        Assert.That(result.Name, Is.EqualTo(request.Name));
        Assert.That(result.Email, Is.EqualTo(request.Email));
        Assert.That(result.Phone, Is.EqualTo(request.Phone));
        Assert.That(result.Address, Is.EqualTo(request.Address));

        Assert.That(supplier.BusinessId, Is.EqualTo(BusinessId));
    }

    [Test]
    public async Task UpdateAsync_ShouldThrowNotFoundException_WhenSupplierBelongsToAnotherBusiness()
    {
        var supplier = new Supplier
        {
            Name = "Supplier A",
            BusinessId = 2
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        var request = new SupplierRequestDto
        {
            Name = "Updated Supplier"
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _service.UpdateAsync(supplier.Id, request));
    }

    [Test]
    public async Task DeleteAsync_ShouldDeleteSupplier()
    {
        var supplier = new Supplier
        {
            Name = "Supplier A",
            BusinessId = BusinessId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        await _service.DeleteAsync(supplier.Id);

        var result = await _context.Suppliers.FindAsync(supplier.Id);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task DeleteAsync_ShouldThrowBusinessException_WhenSupplierHasProducts()
    {
        var supplier = new Supplier
        {
            Name = "Supplier A",
            BusinessId = BusinessId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Product A",
            Sku = "SKU-001",
            Price = 10,
            Quantity = 5,
            CategoryId = 1,
            BusinessId = BusinessId,
            SupplierId = supplier.Id
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<BusinessException>(
            async () => await _service.DeleteAsync(supplier.Id));
    }

    [Test]
    public async Task DeleteAsync_ShouldThrowNotFoundException_WhenSupplierBelongsToAnotherBusiness()
    {
        var supplier = new Supplier
        {
            Name = "Supplier A",
            BusinessId = 2
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _service.DeleteAsync(supplier.Id));
    }

    private class FakeCurrentBusiness(int businessId) : ICurrentBusiness
    {
        public Task<int> GetBusinessIdAsync()
        {
            return Task.FromResult(businessId);
        }
    }
}
