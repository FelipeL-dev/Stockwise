using Stockwise.Api.Dtos;

namespace Stockwise.Api.Abstractions;

public interface ISupplierService
{
    Task<SupplierResponseDto> CreateAsync(SupplierRequestDto request);

    Task<SupplierResponseDto> GetByIdAsync(int id);

    Task<ICollection<SupplierResponseDto>> GetAllAsync();

    Task<SupplierResponseDto> UpdateAsync(int id, SupplierRequestDto request);

    Task DeleteAsync(int id);
}