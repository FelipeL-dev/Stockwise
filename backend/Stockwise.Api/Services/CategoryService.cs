using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Exceptions;
using Stockwise.Api.Abstractions;

namespace Stockwise.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly StockwiseDbContext _context;
    private readonly ICurrentBusiness _currentBusiness;
    
    public CategoryService(StockwiseDbContext context, ICurrentBusiness currentBusiness)
    {
        _context = context;
        _currentBusiness = currentBusiness;
    }

    private static CategoryResponseDto MapToResponseDto(Category category)
    {
        CategoryResponseDto dto = new()
        {
            Id = category.Id,
            Name =  category.Name,
            Description = category.Description,
        };

        return dto;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        var categories = await _context.Categories.Where(c => c.BusinessId == businessId).Select(c => new CategoryResponseDto()
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description
        }).ToListAsync();
        return categories;
    }

    public async Task<CategoryResponseDto> GetByIdAsync(int id)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id &&  c.BusinessId == businessId);
        
        if(category == null)
            throw new NotFoundException("Category not found");
        
        return MapToResponseDto(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        Category category = new()
        {
            Name = dto.Name,
            Description = dto.Description,
            BusinessId = businessId
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return MapToResponseDto(category);
    }
    
    public async Task UpdateAsync(int id, CategoryUpdateDto dto)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        Category? category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id &&  c.BusinessId == businessId);
        
        if (category == null)
            throw new NotFoundException("Category not found");
        
        category.Name = dto.Name;
        category.Description = dto.Description;
        await _context.SaveChangesAsync();
    }
    
    public async Task DeleteAsync(int id)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id &&  c.BusinessId == businessId);
        
        if (category == null)
            throw new NotFoundException("Category not found");
        
        var hasProducts = await _context.Products
            .AnyAsync(p => p.CategoryId == id && p.BusinessId == businessId);

        if (hasProducts)
            throw new BusinessException("You cannot delete categories with products in them");
        
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }
    
}