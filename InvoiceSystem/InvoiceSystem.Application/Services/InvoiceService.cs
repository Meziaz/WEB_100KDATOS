using InvoiceSystem.Application.DTOs;
using InvoiceSystem.Application.Interfaces;
using InvoiceSystem.Domain.Entities;
using InvoiceSystem.Domain.Interfaces;

namespace InvoiceSystem.Application.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InvoiceService(
        IInvoiceRepository invoiceRepository,
        IProductRepository productRepository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork)
    {
        _invoiceRepository = invoiceRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<InvoiceDto>> GetAllAsync()
    {
        var invoices = await _invoiceRepository.GetAllAsync();
        return invoices.Select(i => ToDto(i));
    }

    public async Task<PagedResultDto<InvoiceDto>> GetPagedAsync(int page, int pageSize)
    {
        var (items, total) = await _invoiceRepository.GetPagedAsync(page, pageSize);
        return new PagedResultDto<InvoiceDto>
        {
            Data = items.Select(i => ToDto(i)),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<InvoiceDto?> GetByIdAsync(int id)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id);
        return invoice == null ? null : ToDto(invoice);
    }

    public async Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto)
    {
        return await _unitOfWork.ExecuteAsync(async () =>
        {
            var invoiceNumber = await _invoiceRepository.GenerateInvoiceNumberAsync();

            var customer = await _customerRepository.GetByIdAsync(dto.CustomerId)
                ?? throw new Exception($"Cliente {dto.CustomerId} no encontrado");

            var details = new List<InvoiceDetail>();

            foreach (var item in dto.Details)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId)
                    ?? throw new Exception($"Producto {item.ProductId} no encontrado");

                var ok = await _productRepository.TryDecreaseStockAsync(product.Id, item.Quantity);
                if (!ok)
                    throw new Exception($"Stock insuficiente para {product.Name}");

                var updatedProduct = await _productRepository.GetByIdAsync(item.ProductId)
                    ?? throw new Exception($"Producto {item.ProductId} no encontrado");

                details.Add(new InvoiceDetail
                {
                    ProductId = updatedProduct.Id,
                    Quantity = item.Quantity,
                    UnitPrice = updatedProduct.Price,
                    Subtotal = updatedProduct.Price * item.Quantity
                });
            }

            var subtotal = details.Sum(d => d.Subtotal);
            var ivaAmount = subtotal * (dto.IvaPercentage / 100);

            var invoice = new Invoice
            {
                InvoiceNumber = invoiceNumber,
                CustomerId = customer.Id,
                Date = DateTime.Now,
                Subtotal = subtotal,
                IvaPercentage = dto.IvaPercentage,
                IvaAmount = ivaAmount,
                Total = subtotal + ivaAmount,
                Details = details
            };

            var created = await _invoiceRepository.CreateAsync(invoice);
            return ToDto(created);
        });
    }

    public async Task DeleteAsync(int id) => await _invoiceRepository.DeleteAsync(id);

    private static InvoiceDto ToDto(Invoice i) => new()
    {
        Id = i.Id,
        InvoiceNumber = i.InvoiceNumber,
        Date = i.Date,
        Subtotal = i.Subtotal,
        IvaPercentage = i.IvaPercentage,
        IvaAmount = i.IvaAmount,
        Total = i.Total,
        Customer = new CustomerDto
        {
            Id = i.Customer.Id,
            Name = i.Customer.Name,
            LastName = i.Customer.LastName,
            Email = i.Customer.Email,
            Phone = i.Customer.Phone,
            Address = i.Customer.Address
        },
        Details = i.Details.Select(d => new InvoiceDetailDto
        {
            ProductId = d.ProductId,
            ProductName = d.Product.Name,
            ProductCode = d.Product.Code,
            Quantity = d.Quantity,
            UnitPrice = d.UnitPrice,
            Subtotal = d.Subtotal
        }).ToList()
    };
}
