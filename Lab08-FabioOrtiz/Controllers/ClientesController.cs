using Microsoft.AspNetCore.Mvc;
using Lab08_FabioOrtiz.Services;

namespace Lab08_FabioOrtiz.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    //ejercicio 1
    [HttpGet("ejercicio1")]
    public IActionResult BuscarPorNombre(string nombre)
    {
        return Ok(_clienteService.BuscarPorNombre(nombre));
    }
}