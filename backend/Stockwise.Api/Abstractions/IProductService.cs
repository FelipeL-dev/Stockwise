using Stockwise.Api.Dtos;

namespace Stockwise.Api.Abstractions;

public interface IProductService
{
    Task<IEnumerable<ProductResponseDto>> GetAllAsync();

    Task<ProductResponseDto> GetByIdAsync(int id);
    
    Task<ProductResponseDto> CreateAsync(ProductCreateDto dto);
    
    Task  UpdateAsync(int id, ProductUpdateDto dto);
    
    Task DeleteAsync(int id);
}