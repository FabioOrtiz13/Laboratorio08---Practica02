using Microsoft.AspNetCore.Mvc;
using Lab08_FabioOrtiz.Services;

namespace Lab08_FabioOrtiz.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    //ejercicio 2
    [HttpGet("ejercicio2")]
    public IActionResult ProductosMayorPrecio(decimal precio)
    {
        return Ok(_productoService.ProductosMayorPrecio(precio));
    }
    
    //ejericio5
    [HttpGet("ejercicio5")]
    public IActionResult ProductoMasCaro()
    {
        return Ok(_productoService.ProductoMasCaro());
    }
    
    //ejericio7
    [HttpGet("ejercicio7")]
    public IActionResult PromedioPrecio()
    {
        return Ok(_productoService.PromedioPrecio());
    }
    
    [HttpGet("ejercicio8")]
    public IActionResult ProductosSinDescripcion()
    {
        return Ok(_productoService.ProductosSinDescripcion());
    }
}