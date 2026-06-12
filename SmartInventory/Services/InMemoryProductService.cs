using SmartInventory.Models;

namespace SmartInventory.Services;

public class InMemoryProductService
{
    private readonly List<Product> _products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Yerba Mate",
            Description = "Yerba mate molida con palo, ideal para preparar mates amargos o dulces.",
            Price = 2500.00m,
            StockQuantity = 120
        },
        new Product
        {
            Id = 2,
            Name = "Leche Entera",
            Description = "Leche entera larga vida en caja de un litro, rica en calcio y vitaminas.",
            Price = 850.00m,
            StockQuantity = 200
        },
        new Product
        {
            Id = 3,
            Name = "Fideos Spaghetti",
            Description = "Fideos tipo spaghetti de sémola de trigo candeal, paquete de 500 gramos.",
            Price = 650.00m,
            StockQuantity = 175
        },
        new Product
        {
            Id = 4,
            Name = "Aceite de Girasol",
            Description = "Aceite de girasol refinado apto para frituras y aderezos, botella de 900 ml.",
            Price = 1800.00m,
            StockQuantity = 90
        },
        new Product
        {
            Id = 5,
            Name = "Arroz Largo Fino",
            Description = "Arroz largo fino doble carolina, paquete de un kilogramo, bajo en sodio.",
            Price = 950.00m,
            StockQuantity = 160
        },
        new Product
        {
            Id = 6,
            Name = "Pan Lactal Blanco",
            Description = "Pan lactal blanco de miga suave, ideal para sándwiches y tostadas, bolsa de 12 rebanadas.",
            Price = 700.00m,
            StockQuantity = 80
        }
    };

    public IEnumerable<Product> GetAll() => _products;
}
