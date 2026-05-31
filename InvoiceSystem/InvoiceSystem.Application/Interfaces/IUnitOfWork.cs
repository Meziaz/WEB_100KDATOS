namespace InvoiceSystem.Application.Interfaces;

public interface IUnitOfWork
{
    Task ExecuteAsync(Func<Task> action);
    Task<T> ExecuteAsync<T>(Func<Task<T>> action);
}

