using Lab08_FabioOrtiz.Models;
using Lab08_FabioOrtiz.Repositories;

namespace Lab08_FabioOrtiz.Services.Implements;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<Order> PedidosDespuesDeFecha(DateTime fecha)
    {
        return _unitOfWork.Repository<Order>()
            .GetAll()
            .Where(o => o.Orderdate > fecha)
            .ToList();
    }
    public object ClienteConMasPedidos()
    {
        return _unitOfWork.Repository<Order>()
            .GetAll()
            .GroupBy(o => o.Clientid)
            .Select(g => new
            {
                ClientId = g.Key,
                TotalPedidos = g.Count()
            })
            .OrderByDescending(x => x.TotalPedidos)
            .FirstOrDefault();
    }
}