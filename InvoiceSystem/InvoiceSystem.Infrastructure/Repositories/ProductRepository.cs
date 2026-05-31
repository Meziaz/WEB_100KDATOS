using InvoiceSystem.Domain.Entities;
using InvoiceSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using InvoiceSystem.Infrastructure.Data;

namespace InvoiceSystem.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
        => await _context.Products
            .Where(p => p.IsActive == true)
            .OrderBy(p => p.Name)
            .Take(500)
            .AsNoTracking()
            .ToListAsync();

    public async Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var total = await _context.Products
            .Where(p => p.IsActive == true)
            .CountAsync();

        var items = await _context.Products
            .Where(p => p.IsActive == true)
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();

        return (items, total);
    }

    public async Task<Product?> GetByIdAsync(int id)
        => await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive == true);

    public async Task<Product> CreateAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        try
        {
            _context.Entry(product).State = EntityState.Modified;
            _context.Entry(product).Property(p => p.RowVersion).OriginalValue = product.RowVersion;
            _context.Entry(product).Property(p => p.RowVersion).IsModified = false;
            await _context.SaveChangesAsync();
            return product;
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new Exception("Este producto fue modificado por otro usuario. Por favor recargue e intente nuevamente.");
        }
    }

    public async Task<bool> TryDecreaseStockAsync(int productId, int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        var affected = await _context.Products
            .Where(p => p.Id == productId && p.Stock >= quantity)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - quantity));
        return affected > 0;
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id)
            ?? throw new Exception($"Producto {id} no encontrado");
        product.IsActive = false;
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Product>> SearchAsync(string term)
        => await _context.Products
            .Where(p => p.Name.Contains(term) ||
                        p.Code.Contains(term))
            .OrderBy(p => p.Name)
            .ToListAsync();
}