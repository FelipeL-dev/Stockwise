
using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Enums;
using Stockwise.Api.Exceptions;
using Stockwise.Api.Services;

namespace Stockwise.Tests.Services;

public class StockMovementsTests
{
    private const int BusinessId = 1;
    private const int OtherBusinessId = 2;

    private StockwiseDbContext _context = null!;
    private StockMovementService _movementService = null!;

    private class FakeCurrentBusiness(int businessId) : ICurrentBusiness
    {
        public Task<int> GetBusinessIdAsync() => Task.FromResult(businessId);
    }

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<StockwiseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new StockwiseDbContext(options);
        _movementService = new StockMovementService(
            _context,
            new FakeCurrentBusiness(BusinessId));
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.DisposeAsync();
    }

    private async Task<Product> AddProductAsync(
        int businessId = BusinessId,
        int quantity = 5)
    {
        Product product = new()
        {
            Name = "Test",
            Description = "Test",
            Sku = Guid.NewGuid().ToString(),
            Quantity = quantity,
            Price = 100,
            CategoryId = 1,
            BusinessId = businessId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return product;
    }

    private async Task<StockMovement> AddStockMovementAsync(Product product)
    {
        StockMovement movement = new()
        {
            CreatedAt = DateTime.UtcNow,
            NewQuantity = product.Quantity,
            OldQuantity = product.Quantity + 1,
            Movement = -1,
            ProductId = product.Id,
            Product = product,
            Reason = "",
            Type = StockMovementType.Outgoing
        };

        _context.StockMovements.Add(movement);
        await _context.SaveChangesAsync();

        return movement;
    }

    [Test]
    public async Task RegisterIncomingAsync_RegistersMovement()
    {
        var product = await AddProductAsync(quantity: 2);

        StockMovementCreateDto dto = new()
        {
            Reason = "",
            Quantity = 5
        };

        var result = await _movementService.RegisterIncomingAsync(product.Id, dto);

        Assert.That(result.Movement, Is.EqualTo(5));
        Assert.That(result.Type, Is.EqualTo(StockMovementType.Incoming));
        Assert.That(result.ProductId, Is.EqualTo(product.Id));
        Assert.That(result.OldQuantity, Is.EqualTo(2));
        Assert.That(result.NewQuantity, Is.EqualTo(7));
        Assert.That(product.Quantity, Is.EqualTo(7));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task RegisterIncomingAsync_ProductNotFound_ThrowsNotFoundException()
    {
        StockMovementCreateDto dto = new()
        {
            Reason = "",
            Quantity = 5
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.RegisterIncomingAsync(1, dto));
    }

    [Test]
    public async Task RegisterIncomingAsync_ProductBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var product = await AddProductAsync(OtherBusinessId);

        StockMovementCreateDto dto = new()
        {
            Reason = "",
            Quantity = 5
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.RegisterIncomingAsync(product.Id, dto));

        Assert.That(product.Quantity, Is.EqualTo(5));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task RegisterOutgoingAsync_RegistersMovement()
    {
        var product = await AddProductAsync(quantity: 5);

        StockMovementCreateDto dto = new()
        {
            Reason = "",
            Quantity = 2
        };

        var result = await _movementService.RegisterOutgoingAsync(product.Id, dto);

        Assert.That(result.Movement, Is.EqualTo(-2));
        Assert.That(result.Type, Is.EqualTo(StockMovementType.Outgoing));
        Assert.That(result.ProductId, Is.EqualTo(product.Id));
        Assert.That(result.OldQuantity, Is.EqualTo(5));
        Assert.That(result.NewQuantity, Is.EqualTo(3));
        Assert.That(product.Quantity, Is.EqualTo(3));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task RegisterOutgoingAsync_ProductNotFound_ThrowsNotFoundException()
    {
        StockMovementCreateDto dto = new()
        {
            Reason = "",
            Quantity = 5
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.RegisterOutgoingAsync(1, dto));
    }

    [Test]
    public async Task RegisterOutgoingAsync_ProductBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var product = await AddProductAsync(OtherBusinessId);

        StockMovementCreateDto dto = new()
        {
            Reason = "",
            Quantity = 2
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.RegisterOutgoingAsync(product.Id, dto));

        Assert.That(product.Quantity, Is.EqualTo(5));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task RegisterOutgoingAsync_ProductQuantityLessThanMovementQuantity_ThrowsBusinessException()
    {
        var product = await AddProductAsync(quantity: 5);

        StockMovementCreateDto dto = new()
        {
            Reason = "",
            Quantity = 10
        };

        Assert.ThrowsAsync<BusinessException>(
            async () => await _movementService.RegisterOutgoingAsync(product.Id, dto));
    }

    [Test]
    public async Task RegisterAdjustmentAsync_RegistersMovement()
    {
        var product = await AddProductAsync(quantity: 5);

        StockMovementCreateAdjustmentDto dto = new()
        {
            Reason = "",
            Quantity = 2
        };

        var result = await _movementService.RegisterAdjustmentAsync(product.Id, dto);

        Assert.That(result.Movement, Is.EqualTo(-3));
        Assert.That(result.Type, Is.EqualTo(StockMovementType.Adjustment));
        Assert.That(result.ProductId, Is.EqualTo(product.Id));
        Assert.That(result.OldQuantity, Is.EqualTo(5));
        Assert.That(result.NewQuantity, Is.EqualTo(2));
        Assert.That(product.Quantity, Is.EqualTo(2));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task RegisterAdjustmentAsync_RegistersMovementWithZero()
    {
        var product = await AddProductAsync(quantity: 5);

        StockMovementCreateAdjustmentDto dto = new()
        {
            Reason = "",
            Quantity = 0
        };

        var result = await _movementService.RegisterAdjustmentAsync(product.Id, dto);

        Assert.That(result.Movement, Is.EqualTo(-5));
        Assert.That(result.Type, Is.EqualTo(StockMovementType.Adjustment));
        Assert.That(result.ProductId, Is.EqualTo(product.Id));
        Assert.That(result.OldQuantity, Is.EqualTo(5));
        Assert.That(result.NewQuantity, Is.EqualTo(0));
        Assert.That(product.Quantity, Is.EqualTo(0));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task RegisterAdjustmentAsync_AdjustmentNotChangingQuantity_ThrowsBusinessException()
    {
        var product = await AddProductAsync(quantity: 5);

        StockMovementCreateAdjustmentDto dto = new()
        {
            Reason = "",
            Quantity = 5
        };

        Assert.ThrowsAsync<BusinessException>(
            async () => await _movementService.RegisterAdjustmentAsync(product.Id, dto));
    }

    [Test]
    public async Task RegisterAdjustmentAsync_ProductNotFound_ThrowsNotFoundException()
    {
        StockMovementCreateAdjustmentDto dto = new()
        {
            Reason = "",
            Quantity = 5
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.RegisterAdjustmentAsync(1, dto));
    }

    [Test]
    public async Task RegisterAdjustmentAsync_ProductBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var product = await AddProductAsync(OtherBusinessId);

        StockMovementCreateAdjustmentDto dto = new()
        {
            Reason = "",
            Quantity = 10
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.RegisterAdjustmentAsync(product.Id, dto));

        Assert.That(product.Quantity, Is.EqualTo(5));
        Assert.That(await _context.StockMovements.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task GetByIdAsync_GetsSuccessfully()
    {
        var product = await AddProductAsync();
        var movement = await AddStockMovementAsync(product);

        var result = await _movementService.GetByIdAsync(movement.Id);

        Assert.That(result.Movement, Is.EqualTo(movement.Movement));
        Assert.That(result.ProductId, Is.EqualTo(product.Id));
        Assert.That(result.OldQuantity, Is.EqualTo(movement.OldQuantity));
    }

    [Test]
    public async Task GetByIdAsync_MovementBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var product = await AddProductAsync(OtherBusinessId);
        var movement = await AddStockMovementAsync(product);

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.GetByIdAsync(movement.Id));
    }

    [Test]
    public async Task GetByIdAsync_NoStockMovement_ThrowsNotFoundException()
    {
        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.GetByIdAsync(1));
    }

    [Test]
    public async Task GetByProductIdAsync_EmptyHistory_ReturnsEmptyCollection()
    {
        var product = await AddProductAsync();

        var result = await _movementService.GetByProductIdAsync(product.Id);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetByProductIdAsync_GetsSuccessfully()
    {
        var product = await AddProductAsync();
        var movement = await AddStockMovementAsync(product);

        var result = (await _movementService.GetByProductIdAsync(product.Id)).ToList();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Movement, Is.EqualTo(movement.Movement));
        Assert.That(result[0].ProductId, Is.EqualTo(product.Id));
        Assert.That(result[0].OldQuantity, Is.EqualTo(movement.OldQuantity));
        Assert.That(result[0].NewQuantity, Is.EqualTo(movement.NewQuantity));
    }

    [Test]
    public async Task GetByProductIdAsync_ProductBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var product = await AddProductAsync(OtherBusinessId);

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _movementService.GetByProductIdAsync(product.Id));
    }
}
