
using InvoiceSystem.Application.DTOs;

namespace InvoiceSystem.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<PagedResultDto<ProductDto>> GetPagedAsync(int page, int pageSize);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto dto);
    Task<ProductDto> UpdateAsync(int id, CreateProductDto dto);
    Task DeleteAsync(int id);
    Task<IEnumerable<ProductDto>> SearchAsync(string term);
}