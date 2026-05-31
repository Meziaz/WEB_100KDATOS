using InvoiceSystem.Application.DTOs;

namespace InvoiceSystem.Application.Interfaces;

public interface IInvoiceService
{
    Task<IEnumerable<InvoiceDto>> GetAllAsync();
    Task<PagedResultDto<InvoiceDto>> GetPagedAsync(int page, int pageSize);
    Task<InvoiceDto?> GetByIdAsync(int id);
    Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto);
    Task DeleteAsync(int id);
}