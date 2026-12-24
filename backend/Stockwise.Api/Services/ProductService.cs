using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Exceptions;

namespace Stockwise.Api.Services;

public class ProductService : IProductService
{
    private readonly StockwiseDbContext _context;
    private readonly ICurrentBusiness _currentBusiness;
    
    public ProductService(StockwiseDbContext context, ICurrentBusiness currentBusiness)
    {
        _context = context;
        _currentBusiness = currentBusiness;
    }

    private static ProductResponseDto MapToResponseDto(Product product)
    {
        ProductResponseDto dto = new()
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            Quantity = product.Quantity,
            SupplierId = product.SupplierId,
        };
        return dto;
    }
    
    public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();

        return await _context.Products
            .Where(p => p.BusinessId == businessId)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                Description = p.Description,
                Price = p.Price,
                CategoryId = p.CategoryId,
                Quantity = p.Quantity,
                SupplierId =  p.SupplierId,
            })
            .ToListAsync();
    }

    public async Task<ProductResponseDto> GetByIdAsync(int id)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        Product? product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.BusinessId == businessId);
        
        if (product is null)
           throw new NotFoundException("Product not found");
        
        return MapToResponseDto(product);;
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();

        Product product = new()
        {
            Name = dto.Name,
            CategoryId = dto.CategoryId,
            Sku = dto.Sku,
            Description = dto.Description,
            Price = dto.Price,
            BusinessId = businessId,
            SupplierId = dto.SupplierId,
        };

        if (await _context.Products.AnyAsync(
                x => x.Sku == dto.Sku && x.BusinessId == businessId))
            throw new BusinessException($"Product with Sku {dto.Sku} already exists");

        if (!await _context.Categories.AnyAsync(
                x => x.Id == dto.CategoryId && x.BusinessId == businessId))
            throw new BusinessException($"Category with id {dto.CategoryId} does not exist");
        
        if (dto.SupplierId.HasValue &&
            !await _context.Suppliers.AnyAsync(s =>
                s.Id == dto.SupplierId.Value && s.BusinessId == businessId))
        {
            throw new BusinessException($"Supplier with id {dto.SupplierId} does not exist");
        }

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return MapToResponseDto(product);
    }

    public async Task UpdateAsync(int id, ProductUpdateDto dto)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        Product? product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.BusinessId == businessId);
        
        if(product is null)
            throw new NotFoundException("Product not found");
        
        if(await _context.Products.AnyAsync(x => x.Sku == dto.Sku && x.Id != product.Id && x.BusinessId == businessId))
            throw new BusinessException($"Product with Sku {dto.Sku} already exists");
        
        if(!await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId && x.BusinessId == businessId))
            throw new BusinessException($"Category with id {dto.CategoryId} does not exist");
        
        if (dto.SupplierId.HasValue &&
            !await _context.Suppliers.AnyAsync(s =>
                s.Id == dto.SupplierId.Value && s.BusinessId == businessId))
        {
            throw new BusinessException($"Supplier with id {dto.SupplierId} does not exist");
        }

        product.CategoryId = dto.CategoryId;
        product.Description = dto.Description;
        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Sku = dto.Sku;
        product.SupplierId = dto.SupplierId;
        
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        Product? product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.BusinessId == businessId);
        
        if (product is null)
            throw new NotFoundException($"Product with ID {id} was not found.");
        
        var hasMovements = await _context.StockMovements
            .AnyAsync(sm => sm.ProductId == id);

        if (hasMovements)
            throw new BusinessException(
                "Cannot delete a product with stock movement history.");
        
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
    
    
    
}