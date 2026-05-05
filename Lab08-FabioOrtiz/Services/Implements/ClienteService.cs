using Lab08_FabioOrtiz.Models;
using Lab08_FabioOrtiz.Repositories;

namespace Lab08_FabioOrtiz.Services.Implements;

public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<Client> BuscarPorNombre(string nombre)
    {
        return _unitOfWork.Repository<Client>()
            .GetAll()
            .Where(c => c.Name.StartsWith(nombre))
            .ToList();
    }
}