using InvoiceSystem.Domain.Entities;
using InvoiceSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using InvoiceSystem.Infrastructure.Data;

namespace InvoiceSystem.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
        => await _context.Customers
            .Where(c => c.IsActive == true)
            .OrderBy(c => c.Name)
            .Take(500)
            .AsNoTracking()
            .ToListAsync();

    public async Task<(IEnumerable<Customer> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var total = await _context.Customers
            .Where(c => c.IsActive == true)
            .CountAsync();

        var items = await _context.Customers
            .Where(c => c.IsActive == true)
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();

        return (items, total);
    }

    public async Task<Customer?> GetByIdAsync(int id)
        => await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive == true);

    public async Task<Customer> CreateAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateAsync(Customer customer)
    {
        try
        {
            _context.Entry(customer).State = EntityState.Modified;
            _context.Entry(customer).Property(c => c.RowVersion).OriginalValue = customer.RowVersion;
            _context.Entry(customer).Property(c => c.RowVersion).IsModified = false;
            await _context.SaveChangesAsync();
            return customer;
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new Exception("Este cliente fue modificado por otro usuario. Por favor recargue e intente nuevamente.");
        }
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id)
            ?? throw new Exception($"Cliente {id} no encontrado");
        customer.IsActive = false;
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Customer>> SearchAsync(string term)
        => await _context.Customers
            .Where(c => c.Name.Contains(term) ||
                        c.LastName.Contains(term) ||
                        c.Email.Contains(term))
            .OrderBy(c => c.Name)
            .ToListAsync();
}