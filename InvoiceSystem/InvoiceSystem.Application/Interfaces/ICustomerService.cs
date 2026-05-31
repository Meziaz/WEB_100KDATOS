using InvoiceSystem.Application.DTOs;

namespace InvoiceSystem.Application.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllAsync();
    Task<PagedResultDto<CustomerDto>> GetPagedAsync(int page, int pageSize);
    Task<CustomerDto?> GetByIdAsync(int id);
    Task<CustomerDto> CreateAsync(CreateCustomerDto dto);
    Task<CustomerDto> UpdateAsync(int id, CreateCustomerDto dto);
    Task DeleteAsync(int id);
    Task<IEnumerable<CustomerDto>> SearchAsync(string term);
}