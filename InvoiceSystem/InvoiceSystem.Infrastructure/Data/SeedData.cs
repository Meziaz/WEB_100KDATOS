using InvoiceSystem.Domain.Entities;
namespace InvoiceSystem.Infrastructure.Data;
public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        var hasCustomers = context.Customers.Count() > 0;
        var hasProducts = context.Products.Count() > 0;

        if (hasCustomers && hasProducts) return;

        if (!hasCustomers)
        {
            context.Customers.AddRange(
                new Customer { Name = "Juan", LastName = "Pérez", Email = "juan.perez@email.com", Phone = "0991234567", Address = "Av. Principal 123" },
                new Customer { Name = "María", LastName = "Gómez", Email = "maria.gomez@email.com", Phone = "0987654321", Address = "Calle Secundaria 456" },
                new Customer { Name = "Carlos", LastName = "López", Email = "carlos.lopez@email.com", Phone = "0976543210", Address = "Av. Central 789" },
                new Customer { Name = "Ana", LastName = "Martínez", Email = "ana.martinez@email.com", Phone = "0965432109", Address = "Calle Norte 321" },
                new Customer { Name = "Luis", LastName = "Torres", Email = "luis.torres@email.com", Phone = "0954321098", Address = "Av. Sur 654" }
            );
            context.SaveChanges();
        }

        if (!hasProducts)
        {
            context.Products.AddRange(
                new Product { Code = "P001", Name = "Computadora Dell", Price = 850.00m, Stock = 10 },
                new Product { Code = "P002", Name = "Computadora HP", Price = 750.00m, Stock = 15 },
                new Product { Code = "P003", Name = "Monitor Samsung", Price = 250.00m, Stock = 20 },
                new Product { Code = "P004", Name = "Teclado Logitech", Price = 45.00m, Stock = 50 },
                new Product { Code = "P005", Name = "Mouse Inalámbrico", Price = 25.00m, Stock = 60 },
                new Product { Code = "P006", Name = "Impresora Epson", Price = 320.00m, Stock = 8 },
                new Product { Code = "P007", Name = "Laptop Asus", Price = 950.00m, Stock = 12 },
                new Product { Code = "P008", Name = "Disco Duro 1TB", Price = 80.00m, Stock = 30 }
            );
            context.SaveChanges();
        }
    }
}