using Lab08_FabioOrtiz.Models;
using Lab08_FabioOrtiz.Models.DTOs;
using Lab08_FabioOrtiz.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Lab08_FabioOrtiz.Services.Implements;

public class OrderDetailService : IOrderDetailService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderDetailService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<DetalleProductoOrdenDto> DetallePorOrden(int orderId)
    {
        return _unitOfWork.Repository<Orderdetail>()
            .GetAll()
            .Include(od => od.Product)
            .Where(od => od.Orderid == orderId)
            .Select(od => new DetalleProductoOrdenDto
            {
                Producto = od.Product.Name,
                Cantidad = od.Quantity
            })
            .ToList();
    }
    public int TotalProductosPorOrden(int orderId)
    {
        return _unitOfWork.Repository<Orderdetail>()
            .GetAll()
            .Where(od => od.Orderid == orderId)
            .Select(od => od.Quantity)
            .Sum();
    }
    
    public List<DetalleProductoOrdenDto> TodosLosPedidosConDetalle()
    {
        return _unitOfWork.Repository<Orderdetail>()
            .GetAll()
            .Include(od => od.Product)
            .Select(od => new DetalleProductoOrdenDto
            {
                Producto = od.Product.Name,
                Cantidad = od.Quantity
            })
            .ToList();
    }
    
    public List<string> ProductosPorCliente(int clientId)
    {
        return _unitOfWork.Repository<Orderdetail>()
            .GetAll()
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(od => od.Order.Clientid == clientId)
            .Select(od => od.Product.Name)
            .ToList();
    }
    
    public List<string> ClientesPorProducto(int productId)
    {
        return _unitOfWork.Repository<Orderdetail>()
            .GetAll()
            .Include(od => od.Order)
            .ThenInclude(o => o.Client)
            .Where(od => od.Productid == productId)
            .Select(od => od.Order.Client.Name)
            .ToList();
    }
}