namespace Lab08_FabioOrtiz.Repositories;

public interface IUnitOfWork
{
    IGenericRepository<T> Repository<T>() where T : class;
}