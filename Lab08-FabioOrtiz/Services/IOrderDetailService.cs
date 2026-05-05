using Lab08_FabioOrtiz.Models.DTOs;

namespace Lab08_FabioOrtiz.Services;

public interface IOrderDetailService
{
    List<DetalleProductoOrdenDto> DetallePorOrden(int orderId);
    int TotalProductosPorOrden(int orderId);
    List<DetalleProductoOrdenDto> TodosLosPedidosConDetalle();
    List<string> ProductosPorCliente(int clientId);
    List<string> ClientesPorProducto(int productId);
}