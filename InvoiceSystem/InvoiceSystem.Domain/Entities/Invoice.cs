
namespace InvoiceSystem.Domain.Entities;

public class Invoice
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public decimal Subtotal { get; set; }
    public decimal IvaPercentage { get; set; } = 15;
    public decimal IvaAmount { get; set; }
    public decimal Total { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public ICollection<InvoiceDetail> Details { get; set; } = new List<InvoiceDetail>();
}