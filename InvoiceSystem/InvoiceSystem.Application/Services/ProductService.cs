
using InvoiceSystem.Application.DTOs;
using InvoiceSystem.Application.Interfaces;
using InvoiceSystem.Domain.Entities;
using InvoiceSystem.Domain.Interfaces;

namespace InvoiceSystem.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();
        return products.Select(p => ToDto(p));
    }

    public async Task<PagedResultDto<ProductDto>> GetPagedAsync(int page, int pageSize)
    {
        var (items, total) = await _repository.GetPagedAsync(page, pageSize);
        return new PagedResultDto<ProductDto>
        {
            Data = items.Select(p => ToDto(p)),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product == null ? null : ToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Code = dto.Code,
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock
        };
        var created = await _repository.CreateAsync(product);
        return ToDto(created);
    }

    public async Task<ProductDto> UpdateAsync(int id, CreateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id)
            ?? throw new Exception($"Producto {id} no encontrado");

        product.Code = dto.Code;
        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.RowVersion = dto.RowVersion;

        var updated = await _repository.UpdateAsync(product);
        return ToDto(updated);
    }

    public async Task DeleteAsync(int id) => await _repository.DeleteAsync(id);

    public async Task<IEnumerable<ProductDto>> SearchAsync(string term)
    {
        var products = await _repository.SearchAsync(term);
        return products.Select(p => ToDto(p));
    }

    private static ProductDto ToDto(Product p) => new()
    {
        Id = p.Id,
        Code = p.Code,
        Name = p.Name,
        Price = p.Price,
        Stock = p.Stock,
        RowVersion = p.RowVersion
    };
}