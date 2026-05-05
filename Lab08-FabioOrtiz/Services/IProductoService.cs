using Lab08_FabioOrtiz.Models;

namespace Lab08_FabioOrtiz.Services;

public interface IProductoService
{
    List<Product> ProductosMayorPrecio(decimal precio);
    Product ProductoMasCaro();
    decimal PromedioPrecio();
    List<Product> ProductosSinDescripcion();
}