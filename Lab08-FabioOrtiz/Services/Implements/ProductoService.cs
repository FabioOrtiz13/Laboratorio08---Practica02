using Lab08_FabioOrtiz.Models;
using Lab08_FabioOrtiz.Repositories;

namespace Lab08_FabioOrtiz.Services.Implements;

public class ProductoService : IProductoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<Product> ProductosMayorPrecio(decimal precio)
    {
        return _unitOfWork.Repository<Product>()
            .GetAll()
            .Where(p => p.Price > precio)
            .ToList();
    }
    public Product ProductoMasCaro()
    {
        return _unitOfWork.Repository<Product>()
            .GetAll()
            .OrderByDescending(p => p.Price)
            .FirstOrDefault();
    }
    public decimal PromedioPrecio()
    {
        return _unitOfWork.Repository<Product>()
            .GetAll()
            .Average(p => p.Price);
    }
    
    public List<Product> ProductosSinDescripcion()
    {
        return _unitOfWork.Repository<Product>()
            .GetAll()
            .Where(p => p.Description == null || p.Description == "")
            .ToList();
    }
}