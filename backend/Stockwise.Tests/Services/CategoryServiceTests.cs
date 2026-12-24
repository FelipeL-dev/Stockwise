
using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Exceptions;
using Stockwise.Api.Services;

namespace Stockwise.Tests.Services;

public class CategoryServiceTests
{
    private const int BusinessId = 1;
    private const int OtherBusinessId = 2;

    private StockwiseDbContext _context = null!;
    private CategoryService _categoryService = null!;

    private class FakeCurrentBusiness(int businessId) : ICurrentBusiness
    {
        public Task<int> GetBusinessIdAsync()
        {
            return Task.FromResult(businessId);
        }
    }

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<StockwiseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new StockwiseDbContext(options);
        _categoryService = new CategoryService(
            _context,
            new FakeCurrentBusiness(BusinessId)
        );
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
            Name = "TestCategory",
            Description = "Test category description",
            BusinessId = businessId
        };
    }

    [Test]
    public async Task GetAllCategoriesAsync_WhenCategoriesExist_ReturnsOnlyCurrentBusinessCategories()
    {
        var category = CreateCategory();
        var otherCategory = CreateCategory(OtherBusinessId);
        otherCategory.Name = "OtherCategory";

        _context.Categories.AddRange(category, otherCategory);
        await _context.SaveChangesAsync();

        var result = await _categoryService.GetAllAsync();

        Assert.That(result.Count() , Is.EqualTo(1));
        Assert.That(result.First().Name, Is.EqualTo(category.Name));
        Assert.That(result.First().Id, Is.EqualTo(category.Id));
    }

    [Test]
    public async Task GetAllCategoriesAsync_WhenNoCategoriesExist_ReturnsEmptyList()
    {
        var result = await _categoryService.GetAllAsync();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetCategoryByIdAsync_WhenCategoryExists_ReturnsCategory()
    {
        var category = CreateCategory();

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var result = await _categoryService.GetByIdAsync(category.Id);

        Assert.That(result.Id, Is.EqualTo(category.Id));
        Assert.That(result.Name, Is.EqualTo(category.Name));
        Assert.That(result.Description, Is.EqualTo(category.Description));
    }

    [Test]
    public async Task GetCategoryByIdAsync_WhenCategoryBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var category = CreateCategory(OtherBusinessId);

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _categoryService.GetByIdAsync(category.Id));
    }

    [Test]
    public void GetCategoryByIdAsync_WhenCategoryDoesNotExist_ThrowsNotFoundException()
    {
        Assert.ThrowsAsync<NotFoundException>(
            async () => await _categoryService.GetByIdAsync(1));
    }

    [Test]
    public async Task CreateCategoryAsync_CreatesCategoryWithCurrentBusinessId()
    {
        var dto = new CategoryCreateDto
        {
            Name = "TestCategory",
            Description = "Test category description"
        };

        var result = await _categoryService.CreateAsync(dto);

        var createdCategory = await _context.Categories.FindAsync(result.Id);

        Assert.That(result.Name, Is.EqualTo(dto.Name));
        Assert.That(result.Description, Is.EqualTo(dto.Description));
        Assert.That(createdCategory!.BusinessId, Is.EqualTo(BusinessId));
    }

    [Test]
    public async Task UpdateCategoryAsync_UpdatesCategory()
    {
        var category = CreateCategory();

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var dto = new CategoryUpdateDto
        {
            Name = "UpdatedCategory",
            Description = "Updated description"
        };

        await _categoryService.UpdateAsync(category.Id, dto);

        var updatedCategory = await _categoryService.GetByIdAsync(category.Id);

        Assert.That(updatedCategory.Name, Is.EqualTo(dto.Name));
        Assert.That(updatedCategory.Description, Is.EqualTo(dto.Description));
    }

    [Test]
    public async Task UpdateCategoryAsync_WhenCategoryBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var category = CreateCategory(OtherBusinessId);

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var dto = new CategoryUpdateDto
        {
            Name = "UpdatedCategory",
            Description = "Updated description"
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _categoryService.UpdateAsync(category.Id, dto));
    }

    [Test]
    public void UpdateCategoryAsync_WhenCategoryDoesNotExist_ThrowsNotFoundException()
    {
        var dto = new CategoryUpdateDto
        {
            Name = "TestCategory",
            Description = "Test category description"
        };

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _categoryService.UpdateAsync(1, dto));
    }

    [Test]
    public async Task DeleteCategoryAsync_DeletesCategory()
    {
        var category = CreateCategory();

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        await _categoryService.DeleteAsync(category.Id);

        var deletedCategory = await _context.Categories.FindAsync(category.Id);

        Assert.That(deletedCategory, Is.Null);
    }

    [Test]
    public async Task DeleteCategoryAsync_WhenCategoryBelongsToAnotherBusiness_ThrowsNotFoundException()
    {
        var category = CreateCategory(OtherBusinessId);

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<NotFoundException>(
            async () => await _categoryService.DeleteAsync(category.Id));
    }

    [Test]
    public void DeleteCategoryAsync_WhenCategoryDoesNotExist_ThrowsNotFoundException()
    {
        Assert.ThrowsAsync<NotFoundException>(
            async () => await _categoryService.DeleteAsync(1));
    }

    [Test]
    public async Task DeleteCategoryAsync_WhenProductsExist_ThrowsBusinessException()
    {
        var category = CreateCategory();

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var product = new Product
        {
            Name = "TestProduct",
            Description = "Test product description",
            Sku = "TestSku",
            CategoryId = category.Id,
            BusinessId = BusinessId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<BusinessException>(
            async () => await _categoryService.DeleteAsync(category.Id));
    }
}
