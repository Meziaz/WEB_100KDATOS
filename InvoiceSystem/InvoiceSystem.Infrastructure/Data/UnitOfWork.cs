using InvoiceSystem.Application.Interfaces;

namespace InvoiceSystem.Infrastructure.Data;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(Func<Task> action)
    {
        await ExecuteAsync(async () =>
        {
            await action();
            return true;
        });
    }

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var result = await action();
            await tx.CommitAsync();
            return result;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}

