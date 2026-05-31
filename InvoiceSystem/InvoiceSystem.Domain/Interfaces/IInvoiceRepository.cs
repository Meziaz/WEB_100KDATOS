using InvoiceSystem.Domain.Entities;

namespace InvoiceSystem.Domain.Interfaces;

public interface IInvoiceRepository
{
    Task<IEnumerable<Invoice>> GetAllAsync();
    Task<(IEnumerable<Invoice> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
    Task<Invoice?> GetByIdAsync(int id);
    Task<Invoice> CreateAsync(Invoice invoice);
    Task DeleteAsync(int id);
    Task<string> GenerateInvoiceNumberAsync();
}