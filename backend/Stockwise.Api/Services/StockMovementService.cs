using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Enums;
using Stockwise.Api.Exceptions;

namespace Stockwise.Api.Services;

public class StockMovementService : IStockMovementService
{
    private readonly StockwiseDbContext _context;
    private readonly ICurrentBusiness _currentBusiness;
    
    public StockMovementService(StockwiseDbContext context, ICurrentBusiness currentBusiness)
    {
        _context = context;
        _currentBusiness = currentBusiness;
    }

    private static StockMovementResponseDto MapToResponseDto(StockMovement stockMovement)
    {
        return new StockMovementResponseDto()
        {
            Id = stockMovement.Id,
            ProductId = stockMovement.ProductId,
            Movement = stockMovement.Movement,
            OldQuantity =  stockMovement.OldQuantity,
            NewQuantity =  stockMovement.NewQuantity,
            CreatedAt = stockMovement.CreatedAt,
            Reason = stockMovement.Reason,
            Type = stockMovement.Type
        };
    }

    public async Task<StockMovementResponseDto> RegisterIncomingAsync(int productId, StockMovementCreateDto dto)
    {

        var businessId = await _currentBusiness.GetBusinessIdAsync();
        Product? product =  await _context.Products.FirstOrDefaultAsync(p  => p.Id == productId && p.BusinessId == businessId);
        
        if(product == null)
            throw new NotFoundException("Product not found");
        
        if(dto.Quantity <= 0)
            throw new BusinessException("Incoming stock movements must be positive");
        
        StockMovement stockMovement = new()
        {
            CreatedAt = DateTime.UtcNow,
            Reason = dto.Reason,
            OldQuantity = product.Quantity,
            Movement =  dto.Quantity,
            NewQuantity = dto.Quantity + product.Quantity,
            Type = StockMovementType.Incoming,
            ProductId = product.Id,
            Product = product
        };
        
        
        _context.StockMovements.Add(stockMovement);
        product.Quantity += stockMovement.Movement;
        await _context.SaveChangesAsync();
        
        return MapToResponseDto(stockMovement);
    }

    public async Task<StockMovementResponseDto> RegisterOutgoingAsync(int productId, StockMovementCreateDto dto)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        Product? product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId && p.BusinessId == businessId);
        
        if(product == null)
            throw new NotFoundException("Product not found");
        
        if(product.Quantity < dto.Quantity)
            throw new BusinessException("Insufficient stock");
        
        if(dto.Quantity <= 0)
            throw new BusinessException("Outgoing stock movements must be positive");
        
        StockMovement stockMovement = new()
        {
            CreatedAt = DateTime.UtcNow,
            OldQuantity = product.Quantity,
            Movement =  -dto.Quantity,
            NewQuantity = product.Quantity - dto.Quantity,
            Type = StockMovementType.Outgoing,
            Reason = dto.Reason,
            ProductId = product.Id,
            Product = product
        };
        
        _context.StockMovements.Add(stockMovement);
        
        product.Quantity += stockMovement.Movement;
        await _context.SaveChangesAsync();
        return MapToResponseDto(stockMovement);
    }

    public async Task<StockMovementResponseDto> RegisterAdjustmentAsync(int productId, StockMovementCreateAdjustmentDto dto)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        Product? product = await _context.Products.FirstOrDefaultAsync(p =>  p.Id == productId && p.BusinessId == businessId);
        
        if(product == null)
            throw new NotFoundException("Product not found");
        
        if(product.Quantity  == dto.Quantity)
                throw new  BusinessException("Adjustment quantity must differ from current stock");
        
        if (dto.Quantity < 0)
            throw new BusinessException("Adjustment quantity cannot be negative");
        
        StockMovement stockMovement = new()
        {
            CreatedAt = DateTime.UtcNow,
            NewQuantity = dto.Quantity,
            OldQuantity = product.Quantity,
            Movement = dto.Quantity - product.Quantity,
            Type = StockMovementType.Adjustment,
            Reason =  dto.Reason,
            ProductId =  productId,
            Product = product
        };
        
        _context.StockMovements.Add(stockMovement);
        product.Quantity = dto.Quantity;
        await _context.SaveChangesAsync();
        return MapToResponseDto(stockMovement);
    }

    public async Task<StockMovementResponseDto> GetByIdAsync(int id)
    {
        var  businessId = await _currentBusiness.GetBusinessIdAsync();
        
        StockMovement? stockMovement = await _context.StockMovements.FirstOrDefaultAsync(sm => sm.Id == id && sm.Product.BusinessId == businessId);
        
        if(stockMovement == null)
            throw new NotFoundException("Stock Movement not found");
        
        return MapToResponseDto(stockMovement);
    }

    public async Task<IEnumerable<StockMovementResponseDto>> GetByProductIdAsync(int productId)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();
        
        if (!await _context.Products.AnyAsync(p => p.Id == productId &&  p.BusinessId == businessId))
            throw new NotFoundException("Product not found");

        var stockMovements = await _context.StockMovements
            .Where(m => m.ProductId == productId && m.Product.BusinessId == businessId)
            .Select(m => new StockMovementResponseDto
            {
                Id = m.Id,
                ProductId = m.ProductId,
                OldQuantity = m.OldQuantity,
                NewQuantity = m.NewQuantity,
                Movement =  m.Movement,
                CreatedAt = m.CreatedAt,
                Reason = m.Reason,
                Type = m.Type
            })
            .ToListAsync();

        return stockMovements;
    }
}