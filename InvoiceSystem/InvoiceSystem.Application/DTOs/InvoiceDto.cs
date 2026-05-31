
namespace InvoiceSystem.Application.DTOs;

public class InvoiceDto
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Subtotal { get; set; }
    public decimal IvaPercentage { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal Total { get; set; }
    public CustomerDto Customer { get; set; } = null!;
    public List<InvoiceDetailDto> Details { get; set; } = new();
}

public class InvoiceDetailDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

public class CreateInvoiceDto
{
    public int CustomerId { get; set; }
    public decimal IvaPercentage { get; set; } = 15;
    public List<CreateInvoiceDetailDto> Details { get; set; } = new();
}

public class CreateInvoiceDetailDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}