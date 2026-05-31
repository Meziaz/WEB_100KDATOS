using InvoiceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvoiceSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.Property(c => c.LastName).IsRequired().HasMaxLength(100);
            e.Property(c => c.Email).IsRequired().HasMaxLength(150);
            e.Property(c => c.IsActive)
                .HasColumnType("NUMBER(1)")
                .HasConversion(v => v ? 1 : 0, v => v == 1);
            e.HasIndex(c => c.Email).IsUnique();
            e.Property(c => c.RowVersion).IsRowVersion().HasColumnName("ROW_VERSION");
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Code).IsRequired().HasMaxLength(50);
            e.Property(p => p.Name).IsRequired().HasMaxLength(150);
            e.Property(p => p.Price).HasColumnType("decimal(18,2)");
            e.Property(p => p.IsActive)
                .HasColumnType("NUMBER(1)")
                .HasConversion(v => v ? 1 : 0, v => v == 1);
            e.HasIndex(p => p.Code).IsUnique();
            e.Property(p => p.RowVersion).IsRowVersion().HasColumnName("ROW_VERSION");
        });

        modelBuilder.Entity<Invoice>(e =>
        {
            e.HasKey(i => i.Id);
            e.Property(i => i.InvoiceNumber).IsRequired().HasMaxLength(20);
            e.Property(i => i.Subtotal).HasColumnType("decimal(18,2)");
            e.Property(i => i.IvaPercentage).HasColumnType("decimal(5,2)");
            e.Property(i => i.IvaAmount).HasColumnType("decimal(18,2)");
            e.Property(i => i.Total).HasColumnType("decimal(18,2)");
            e.HasIndex(i => i.InvoiceNumber).IsUnique();
            e.Property(i => i.RowVersion).IsRowVersion().HasColumnName("ROW_VERSION");
            e.HasOne(i => i.Customer)
             .WithMany(c => c.Invoices)
             .HasForeignKey(i => i.CustomerId);
        });

        modelBuilder.Entity<InvoiceDetail>(e =>
        {
            e.HasKey(d => d.Id);
            e.Property(d => d.UnitPrice).HasColumnType("decimal(18,2)");
            e.Property(d => d.Subtotal).HasColumnType("decimal(18,2)");
            e.HasOne(d => d.Invoice)
             .WithMany(i => i.Details)
             .HasForeignKey(d => d.InvoiceId);
            e.HasOne(d => d.Product)
             .WithMany(p => p.InvoiceDetails)
             .HasForeignKey(d => d.ProductId);
        });
    }
}