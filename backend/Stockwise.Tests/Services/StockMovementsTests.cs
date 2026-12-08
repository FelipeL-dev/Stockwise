using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Enums;
using Stockwise.Api.Exceptions;
using Stockwise.Api.Services;

namespace Stockwise.Tests.Services;

public class StockMovementsTests
{
    
    private StockwiseDbContext _context = null!;
    private StockMovementService _movementService = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<StockwiseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new StockwiseDbContext(options);
        _movementService = new StockMovementService(_context);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.DisposeAsync();
    }

    [Test]
    public async Task RegisterIncomingAsync_RegistersMovement()
    {

        Product product = new()
        {
            Name = "Test",
            Description = "Test",
            Quantity = 2,
            Price = 100,
            Sku = "TestSku",
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        
        StockMovementCreateDto stockMovement = new()
        {
            Reason = "",
            Quantity = 5,
        };
        
        var result = await _movementService.RegisterIncomingAsync(product.Id, stockMovement);
        
        
        Assert.That(result.Movement, Is.EqualTo(5));
        Assert.That(result.Type, Is.EqualTo(StockMovementType.Incoming));
        Assert.That(result.ProductId , Is.EqualTo(product.Id));
        Assert.That(product.Quantity, Is.EqualTo(result.OldQuantity + result.Movement));
        Assert.That(result.OldQuantity, Is.EqualTo(2));
        Assert.That(result.NewQuantity, Is.EqualTo(7));
        Assert.That(product.Quantity, Is.EqualTo(7));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task RegisterIncomingAsync_ProductNotFound_ThrowsNotFoundException()
    {
        StockMovementCreateDto stockMovement = new()
        {
            Reason = "",
            Quantity = 5,
        };
        Assert.ThrowsAsync<NotFoundException>(async () => await _movementService.RegisterIncomingAsync(1, stockMovement));
    }

    [Test]
    public async Task RegisterOutgoingAsync_RegistersMovement()
    {
        
        Product product = new()
        {
            Name = "Test",
            Description = "Test",
            Quantity = 5,
            Price = 100,
            Sku = "TestSku",
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        
        StockMovementCreateDto stockMovement = new()
        {
            Reason = "",
            Quantity = 2,
        };
        
        var result = await _movementService.RegisterOutgoingAsync(product.Id, stockMovement);
        
        
        Assert.That(result.Movement, Is.EqualTo(-2));
        Assert.That(result.Type, Is.EqualTo(StockMovementType.Outgoing));
        Assert.That(result.ProductId , Is.EqualTo(product.Id));
        Assert.That(product.Quantity, Is.EqualTo(result.OldQuantity + result.Movement));
        Assert.That(result.OldQuantity, Is.EqualTo(5));
        Assert.That(result.NewQuantity, Is.EqualTo(3));
        Assert.That(product.Quantity, Is.EqualTo(3));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(1));
    }
    
    [Test]
    public async Task RegisterOutgoingAsync_ProductNotFound_ThrowsNotFoundException()
    {
        StockMovementCreateDto stockMovement = new()
        {
            Reason = "",
            Quantity = 5,
        };
        Assert.ThrowsAsync<NotFoundException>(async () => await _movementService.RegisterOutgoingAsync(1, stockMovement));
    }
    
    [Test]
    public async Task RegisterOutgoingAsync_ProductQuantityLessThanMovementQuantity_ThrowsBusinessException()
    {
        
        Product product = new()
        {
            Name = "Test",
            Description = "Test",
            Quantity = 5,
            Price = 100,
            Sku = "TestSku",
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        
        StockMovementCreateDto stockMovement = new()
        {
            Reason = "",
            Quantity = 10,
        };
        
        Assert.ThrowsAsync<BusinessException>(async () => await _movementService.RegisterOutgoingAsync(product.Id, stockMovement));
    }
    
    [Test]
    public async Task RegisterAdjustmentAsync_RegistersMovement()
    {
        
        Product product = new()
        {
            Name = "Test",
            Description = "Test",
            Quantity = 5,
            Price = 100,
            Sku = "TestSku",
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        
        StockMovementCreateAdjustmentDto stockMovement = new()
        {
            Reason = "",
            Quantity = 2,
        };
        
        var result = await _movementService.RegisterAdjustmentAsync(product.Id, stockMovement);
        
        
        Assert.That(result.Movement, Is.EqualTo(-3));
        Assert.That(result.Type, Is.EqualTo(StockMovementType.Adjustment));
        Assert.That(result.ProductId , Is.EqualTo(product.Id));
        Assert.That(product.Quantity, Is.EqualTo(result.NewQuantity));
        Assert.That(result.OldQuantity, Is.EqualTo(5));
        Assert.That(result.NewQuantity, Is.EqualTo(2));
        Assert.That(product.Quantity, Is.EqualTo(2));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(1));
    }
    
    [Test]
    public async Task RegisterAdjustmentAsync_RegistersMovementWith0()
    {
        
        Product product = new()
        {
            Name = "Test",
            Description = "Test",
            Quantity = 5,
            Price = 100,
            Sku = "TestSku",
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        
        StockMovementCreateAdjustmentDto stockMovement = new()
        {
            Reason = "",
            Quantity = 0,
        };
        
        var result = await _movementService.RegisterAdjustmentAsync(product.Id, stockMovement);
        
        
        Assert.That(result.Movement, Is.EqualTo(-5));
        Assert.That(result.Type, Is.EqualTo(StockMovementType.Adjustment));
        Assert.That(result.ProductId , Is.EqualTo(product.Id));
        Assert.That(product.Quantity, Is.EqualTo(result.NewQuantity));
        Assert.That(result.OldQuantity, Is.EqualTo(5));
        Assert.That(result.NewQuantity, Is.EqualTo(0));
        Assert.That(product.Quantity, Is.EqualTo(0));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(1));
    }
    
    [Test]
    public async Task RegisterAdjustmentAsync_AdjustmentNotChangingQuantity_ThrowsBusinessException()
    {
        
        Product product = new()
        {
            Name = "Test",
            Description = "Test",
            Quantity = 5,
            Price = 100,
            Sku = "TestSku",
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        
        StockMovementCreateAdjustmentDto stockMovement = new()
        {
            Reason = "",
            Quantity = 5,
        };
        
        Assert.ThrowsAsync<BusinessException>(async () => await _movementService.RegisterAdjustmentAsync(product.Id, stockMovement));
    }
    
    [Test]
    public async Task RegisterAdjustmentAsync_ProductNotFound_ThrowsNotFoundException()
    {
        StockMovementCreateAdjustmentDto stockMovement = new()
        {
            Reason = "",
            Quantity = 5,
        };
        Assert.ThrowsAsync<NotFoundException>(async () => await _movementService.RegisterAdjustmentAsync(1, stockMovement));
    }

    [Test]
    public async Task GetStockMovementByIdAsync_GetsSuccessfully()
    {  
        var product = new Product
        {
            Name = "Mechanical Keyboard",
            Sku = "KB-001",
            Description = "75% mechanical keyboard",
            Price = 299.90m,
            Quantity = 0,
            CategoryId = 1
        };

        var stockMovement = new StockMovement()
        {
            CreatedAt = DateTime.Now,
            NewQuantity = 1,
            OldQuantity = 2,
            Movement = -1,
            Product = product,
            ProductId = 1,
            Reason = ""
        };
        _context.StockMovements.Add(stockMovement);
        await _context.SaveChangesAsync();

        var result = await _movementService.GetByIdAsync(stockMovement.Id);
        Assert.That(result.Movement, Is.EqualTo(stockMovement.Movement));
        Assert.That(result.ProductId, Is.EqualTo(product.Id));
        Assert.That(result.OldQuantity, Is.EqualTo(stockMovement.OldQuantity));
    }
    
    [Test]
    public async Task GetStockMovementByProductIdAsync_EmptyHistory_ReturnsEmptyCollection()
    {
        Product product = new()
        {
            Name = "Test",
            Sku = "TestSku",
            Price = 100,
            Quantity = 5,
            CategoryId = 1
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var result = await _movementService.GetByProductIdAsync(product.Id);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetStockMovementByIdAsync_NoStockMovement_ThrowsNotFoundException()
    {
        Assert.ThrowsAsync<NotFoundException>(async () => await _movementService.GetByIdAsync(1));
    }


    [Test]
    public async Task GetStockMovementByProductIdAsync_GetsSuccessfully()
    {
        var product = new Product
        {
            Name = "Mechanical Keyboard",
            Sku = "KB-001",
            Description = "75% mechanical keyboard",
            Price = 299.90m,
            Quantity = 0,
            CategoryId = 1
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var stockMovement = new StockMovement
        {
            CreatedAt = DateTime.UtcNow,
            NewQuantity = 1,
            OldQuantity = 2,
            Movement = -1,
            Product = product,
            ProductId = product.Id,
            Reason = "",
            Type = StockMovementType.Outgoing
        };

        _context.StockMovements.Add(stockMovement);
        await _context.SaveChangesAsync();

        var result = (await _movementService.GetByProductIdAsync(product.Id)).ToList();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Movement, Is.EqualTo(stockMovement.Movement));
        Assert.That(result[0].ProductId, Is.EqualTo(product.Id));
        Assert.That(result[0].OldQuantity, Is.EqualTo(stockMovement.OldQuantity));
        Assert.That(result[0].NewQuantity, Is.EqualTo(stockMovement.NewQuantity));
    }
    
}