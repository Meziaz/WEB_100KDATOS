
using InvoiceSystem.Application.DTOs;
using InvoiceSystem.Application.Interfaces;
using InvoiceSystem.Domain.Entities;
using InvoiceSystem.Domain.Interfaces;

namespace InvoiceSystem.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllAsync()
    {
        var customers = await _repository.GetAllAsync();
        return customers.Select(c => ToDto(c));
    }

    public async Task<PagedResultDto<CustomerDto>> GetPagedAsync(int page, int pageSize)
    {
        var (items, total) = await _repository.GetPagedAsync(page, pageSize);
        return new PagedResultDto<CustomerDto>
        {
            Data = items.Select(c => ToDto(c)),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);
        return customer == null ? null : ToDto(customer);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            Name = dto.Name,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address
        };
        var created = await _repository.CreateAsync(customer);
        return ToDto(created);
    }

    public async Task<CustomerDto> UpdateAsync(int id, CreateCustomerDto dto)
    {
        var customer = await _repository.GetByIdAsync(id)
            ?? throw new Exception($"Cliente {id} no encontrado");

        customer.Name = dto.Name;
        customer.LastName = dto.LastName;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.Address = dto.Address;
        customer.RowVersion = Convert.FromBase64String(dto.RowVersion);

        var updated = await _repository.UpdateAsync(customer);
        return ToDto(updated);
    }

    public async Task DeleteAsync(int id) => await _repository.DeleteAsync(id);

    public async Task<IEnumerable<CustomerDto>> SearchAsync(string term)
    {
        var customers = await _repository.SearchAsync(term);
        return customers.Select(c => ToDto(c));
    }

    private static CustomerDto ToDto(Customer c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        LastName = c.LastName,
        Email = c.Email,
        Phone = c.Phone,
        Address = c.Address,
        RowVersion = c.RowVersion != null ? Convert.ToBase64String(c.RowVersion) : string.Empty
    };
}