using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Exceptions;
using Stockwise.Api.Services;

namespace Stockwise.Tests.Services;

public class ProductServiceTests
{
    private StockwiseDbContext _context = null!;
    private ProductService _productService = null!;

    private const int BusinessId = 1;
    private const int OtherBusinessId = 2;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<StockwiseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new StockwiseDbContext(options);
        _productService = new ProductService(
            _context,
            new FakeCurrentBusiness(BusinessId));
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.DisposeAsync();
    }

    private Category CreateCategory(int businessId = BusinessId)
    {
        return new Category
        {
            Name = "Category 1",
            Description = "Test category",
            BusinessId = businessId
        };
    }

    private Product CreateProduct(
        int categoryId,
        int businessId = BusinessId,
        string sku = "KB-001",
        int? supplierId = null)
    {
        return new Product
        {
            Name = "Mechanical Keyboard",
            Sku = sku,
            Description = "75% mechanical keyboard",
            Price = 299.90m,
            Quantity = 10,
            CategoryId = categoryId,
            BusinessId = businessId,
            SupplierId = supplierId
        };
    }

    private ProductCreateDto CreateProductDto(int categoryId)
    {
        return new ProductCreateDto
        {
            Name = "Mechanical Keyboard",
            Sku = "KB-001",
            Description = "75% mechanical keyboard",
            Price = 299.90m,
            CategoryId = categoryId
        };
    }

    private ProductUpdateDto CreateUpdateDto(int categoryId)
    {
        return new ProductUpdateDto
        {
            Name = "Updated Keyboard",
            Sku = "KB-002",
            Description = "Updated description",
            Price = 399.90m,
            CategoryId = categoryId
        };
    }

    // GET BY ID

    [Test]
    public async Task GetByIdAsync_WhenProductExists_ReturnsProduct()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var result = await _productService.GetByIdAsync(product.Id);

        Assert.That(result.Id, Is.EqualTo(product.Id));
        Assert.That(result.Name, Is.EqualTo(product.Name));
        Assert.That(result.Sku, Is.EqualTo(product.Sku));
    }

    [Test]
    public async Task GetByIdAsync_WhenProductBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var category = CreateCategory(OtherBusinessId);
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id, OtherBusinessId);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _productService.GetByIdAsync(product.Id));
    }

    [Test]
    public void GetByIdAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
    {
        Assert.ThrowsAsync<NotFoundException>(
            async () => await _productService.GetByIdAsync(1));
    }

    // GET ALL

    [Test]
    public async Task GetAllAsync_ReturnsOnlyProductsFromCurrentBusiness()
    {
        var category1 = CreateCategory(BusinessId);
        var category2 = CreateCategory(OtherBusinessId);

        _context.Categories.AddRange(category1, category2);
        await _context.SaveChangesAsync();

        var product1 = CreateProduct(category1.Id, BusinessId);
        var product2 = CreateProduct(category2.Id, OtherBusinessId, "KB-002");

        _context.Products.AddRange(product1, product2);
        await _context.SaveChangesAsync();

        var result = (await _productService.GetAllAsync()).ToList();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Id, Is.EqualTo(product1.Id));
    }

    [Test]
    public async Task GetAllAsync_WhenNoProductsExist_ReturnsEmptyCollection()
    {
        var result = await _productService.GetAllAsync();

        Assert.That(result, Is.Empty);
    }

    // CREATE

    [Test]
    public async Task CreateAsync_CreatesProductWithCurrentBusinessId()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var dto = CreateProductDto(category.Id);

        var result = await _productService.CreateAsync(dto);

        var product = await _context.Products.FindAsync(result.Id);

        Assert.That(product, Is.Not.Null);
        Assert.That(product.BusinessId, Is.EqualTo(BusinessId));
        Assert.That(result.Name, Is.EqualTo(dto.Name));
        Assert.That(result.Sku, Is.EqualTo(dto.Sku));
    }

    [Test]
    public async Task CreateAsync_WhenSkuAlreadyExistsInCurrentBusiness_ThrowsBusinessException()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        _context.Products.Add(CreateProduct(category.Id));
        await _context.SaveChangesAsync();

        var dto = CreateProductDto(category.Id);

        Assert.ThrowsAsync<BusinessException>(
            async () => await _productService.CreateAsync(dto));
    }

    [Test]
    public async Task CreateAsync_WhenSkuExistsInAnotherBusiness_CreatesProduct()
    {
        var category1 = CreateCategory();
        var category2 = CreateCategory(OtherBusinessId);

        _context.Categories.AddRange(category1, category2);
        await _context.SaveChangesAsync();

        _context.Products.Add(
            CreateProduct(category2.Id, OtherBusinessId));

        await _context.SaveChangesAsync();

        var dto = CreateProductDto(category1.Id);

        Assert.DoesNotThrowAsync(
            async () => await _productService.CreateAsync(dto));
    }

    [Test]
    public async Task CreateAsync_WhenCategoryBelongsToAnotherBusiness_ThrowsBusinessException()
    {
        var category = CreateCategory(OtherBusinessId);
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var dto = CreateProductDto(category.Id);

        Assert.ThrowsAsync<BusinessException>(
            async () => await _productService.CreateAsync(dto));
    }

    [Test]
    public async Task CreateAsync_WhenCategoryDoesNotExist_ThrowsBusinessException()
    {
        var dto = CreateProductDto(999);

        Assert.ThrowsAsync<BusinessException>(
            async () => await _productService.CreateAsync(dto));
    }

    // UPDATE

    [Test]
    public async Task UpdateAsync_UpdatesProduct()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var dto = CreateUpdateDto(category.Id);

        await _productService.UpdateAsync(product.Id, dto);

        var updatedProduct = await _context.Products.FindAsync(product.Id);

        Assert.That(updatedProduct!.Name, Is.EqualTo(dto.Name));
        Assert.That(updatedProduct.Sku, Is.EqualTo(dto.Sku));
        Assert.That(updatedProduct.Description, Is.EqualTo(dto.Description));
        Assert.That(updatedProduct.Price, Is.EqualTo(dto.Price));
    }

    [Test]
    public async Task UpdateAsync_WhenProductBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var category = CreateCategory(OtherBusinessId);
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id, OtherBusinessId);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var dto = CreateUpdateDto(category.Id);

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _productService.UpdateAsync(product.Id, dto));
    }

    [Test]
    public async Task UpdateAsync_WhenSkuBelongsToAnotherProductInSameBusiness_ThrowsBusinessException()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product1 = CreateProduct(category.Id, sku: "KB-001");
        var product2 = CreateProduct(category.Id, sku: "KB-002");

        _context.Products.AddRange(product1, product2);
        await _context.SaveChangesAsync();

        var dto = CreateUpdateDto(category.Id);
        dto.Sku = "KB-001";

        Assert.ThrowsAsync<BusinessException>(
            async () => await _productService.UpdateAsync(product2.Id, dto));
    }

    [Test]
    public async Task UpdateAsync_WhenKeepingOwnSku_DoesNotThrowException()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var dto = CreateUpdateDto(category.Id);
        dto.Sku = product.Sku;

        Assert.DoesNotThrowAsync(
            async () => await _productService.UpdateAsync(product.Id, dto));
    }

    [Test]
    public async Task UpdateAsync_WhenCategoryBelongsToAnotherBusiness_ThrowsBusinessException()
    {
        var category1 = CreateCategory();
        var category2 = CreateCategory(OtherBusinessId);

        _context.Categories.AddRange(category1, category2);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category1.Id);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var dto = CreateUpdateDto(category2.Id);

        Assert.ThrowsAsync<BusinessException>(
            async () => await _productService.UpdateAsync(product.Id, dto));
    }

    [Test]
    public async Task UpdateAsync_WhenSupplierBelongsToAnotherBusiness_ThrowsBusinessException()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var supplier = new Supplier
        {
            Name = "Other Business Supplier",
            BusinessId = OtherBusinessId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var dto = CreateUpdateDto(category.Id);
        dto.SupplierId = supplier.Id;

        Assert.ThrowsAsync<BusinessException>(
            async () => await _productService.UpdateAsync(product.Id, dto));
    }

    [Test]
    public async Task UpdateAsync_WhenSupplierBelongsToCurrentBusiness_AssignsSupplier()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var supplier = new Supplier
        {
            Name = "Current Business Supplier",
            BusinessId = BusinessId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var dto = CreateUpdateDto(category.Id);
        dto.SupplierId = supplier.Id;

        await _productService.UpdateAsync(product.Id, dto);

        Assert.That(product.SupplierId, Is.EqualTo(supplier.Id));
    }

    // DELETE

    [Test]
    public async Task DeleteAsync_DeletesProduct()
    {
        var category = CreateCategory();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _productService.DeleteAsync(product.Id);

        var deletedProduct = await _context.Products.FindAsync(product.Id);

        Assert.That(deletedProduct, Is.Null);
    }

    [Test]
    public async Task DeleteAsync_WhenProductBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var category = CreateCategory(OtherBusinessId);
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product = CreateProduct(category.Id, OtherBusinessId);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _productService.DeleteAsync(product.Id));
    }

    [Test]
    public void DeleteAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
    {
        Assert.ThrowsAsync<NotFoundException>(
            async () => await _productService.DeleteAsync(1));
    }

    // TEST HELPER

    private class FakeCurrentBusiness(int businessId) : ICurrentBusiness
    {
        public Task<int> GetBusinessIdAsync()
        {
            return Task.FromResult(businessId);
        }
    }
}
