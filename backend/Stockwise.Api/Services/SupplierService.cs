
using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos;
using Stockwise.Api.Entities;
using Stockwise.Api.Exceptions;

namespace Stockwise.Api.Services;

public class SupplierService : ISupplierService
{
    private readonly StockwiseDbContext _context;
    private readonly ICurrentBusiness _currentBusiness;

    public SupplierService(
        StockwiseDbContext context,
        ICurrentBusiness currentBusiness)
    {
        _context = context;
        _currentBusiness = currentBusiness;
    }

    public async Task<SupplierResponseDto> CreateAsync(SupplierRequestDto request)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();

        var supplier = new Supplier
        {
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            BusinessId = businessId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        return MapToResponse(supplier);
    }

    public async Task<SupplierResponseDto> GetByIdAsync(int id)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == id && s.BusinessId == businessId)
            ?? throw new NotFoundException("Supplier not found.");

        return MapToResponse(supplier);
    }

    public async Task<ICollection<SupplierResponseDto>> GetAllAsync()
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();

        var suppliers = await _context.Suppliers
            .Where(s => s.BusinessId == businessId)
            .Select(s => new SupplierResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                Phone = s.Phone,
                Address = s.Address
            })
            .ToListAsync();

        return suppliers;
    }

    public async Task<SupplierResponseDto> UpdateAsync(int id, SupplierRequestDto request)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == id && s.BusinessId == businessId)
            ?? throw new NotFoundException("Supplier not found.");

        supplier.Name = request.Name;
        supplier.Email = request.Email;
        supplier.Phone = request.Phone;
        supplier.Address = request.Address;

        await _context.SaveChangesAsync();

        return MapToResponse(supplier);
    }

    public async Task DeleteAsync(int id)
    {
        var businessId = await _currentBusiness.GetBusinessIdAsync();

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == id && s.BusinessId == businessId)
            ?? throw new NotFoundException("Supplier not found.");

        var hasProducts = await _context.Products
            .AnyAsync(p => p.SupplierId == id && p.BusinessId == businessId);

        if (hasProducts)
            throw new BusinessException("Cannot delete a supplier that is associated with products.");

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
    }

    private static SupplierResponseDto MapToResponse(Supplier supplier)
    {
        return new SupplierResponseDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Email = supplier.Email,
            Phone = supplier.Phone,
            Address = supplier.Address
        };
    }
}
