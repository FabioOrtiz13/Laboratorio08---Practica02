using Lab08_FabioOrtiz.Models;

namespace Lab08_FabioOrtiz.Services;

public interface IOrderService
{
    List<Order> PedidosDespuesDeFecha(DateTime fecha);
    object ClienteConMasPedidos();
}