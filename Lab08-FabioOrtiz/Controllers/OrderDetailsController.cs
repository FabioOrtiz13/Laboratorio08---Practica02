using Microsoft.AspNetCore.Mvc;
using Lab08_FabioOrtiz.Services;

namespace Lab08_FabioOrtiz.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderDetailsController : ControllerBase
{
    private readonly IOrderDetailService _orderDetailService;

    public OrderDetailsController(IOrderDetailService orderDetailService)
    {
        _orderDetailService = orderDetailService;
    }

    // ejercicio 3
    [HttpGet("ejercicio3")]
    public IActionResult DetallePorOrden(int orderId)
    {
        return Ok(_orderDetailService.DetallePorOrden(orderId));
    }
    
    //ejericio 4
    [HttpGet("ejercicio4")]
    public IActionResult TotalProductosPorOrden(int orderId)
    {
        return Ok(_orderDetailService.TotalProductosPorOrden(orderId));
    }
    
    //ejericio 10
    [HttpGet("ejercicio10")]
    public IActionResult TodosLosPedidosConDetalle()
    {
        return Ok(_orderDetailService.TodosLosPedidosConDetalle());
    }
    
    //ejericio 11
    [HttpGet("ejercicio11")]
    public IActionResult ProductosPorCliente(int clientId)
    {
        return Ok(_orderDetailService.ProductosPorCliente(clientId));
    }
    
    //ejercicio 12
    [HttpGet("ejercicio12")]
    public IActionResult ClientesPorProducto(int productId)
    {
        return Ok(_orderDetailService.ClientesPorProducto(productId));
    }
}