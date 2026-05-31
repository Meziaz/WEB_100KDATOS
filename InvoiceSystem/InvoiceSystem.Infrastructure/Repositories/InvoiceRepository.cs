using InvoiceSystem.Domain.Entities;
using InvoiceSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using InvoiceSystem.Infrastructure.Data;

namespace InvoiceSystem.Infrastructure.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly ApplicationDbContext _context;

    public InvoiceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Invoice>> GetAllAsync()
        => await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Details)
                .ThenInclude(d => d.Product)
            .OrderByDescending(i => i.Date)
            .Take(500)
            .ToListAsync();

    public async Task<(IEnumerable<Invoice> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var total = await _context.Invoices.CountAsync();

        var items = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Details)
                .ThenInclude(d => d.Product)
            .OrderByDescending(i => i.Date)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Invoice?> GetByIdAsync(int id)
        => await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Details)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<Invoice> CreateAsync(Invoice invoice)
    {
        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();
        return await GetByIdAsync(invoice.Id) ?? invoice;
    }

    public async Task DeleteAsync(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id)
            ?? throw new Exception($"Factura {id} no encontrada");
        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();
    }

    public async Task<string> GenerateInvoiceNumberAsync()
    {
        var conn = _context.Database.GetDbConnection();
        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT INVOICENUMBERSEQ.NEXTVAL FROM DUAL";
        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt64(result).ToString("D6");
    }
}