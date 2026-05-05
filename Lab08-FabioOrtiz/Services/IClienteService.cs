using Lab08_FabioOrtiz.Models;

namespace Lab08_FabioOrtiz.Services;

public interface IClienteService
{
    List<Client> BuscarPorNombre(string nombre);
}