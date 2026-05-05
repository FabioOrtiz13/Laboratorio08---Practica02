using Microsoft.AspNetCore.Mvc;
using Lab08_FabioOrtiz.Services;

namespace Lab08_FabioOrtiz.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    //ejercicio 6
    [HttpGet("ejercicio6")]
    public IActionResult PedidosDespuesDeFecha(DateTime fecha)
    {
        return Ok(_orderService.PedidosDespuesDeFecha(fecha));
    }
    
    //ejericio 9
    [HttpGet("ejercicio9")]
    public IActionResult ClienteConMasPedidos()
    {
        return Ok(_orderService.ClienteConMasPedidos());
    }
}