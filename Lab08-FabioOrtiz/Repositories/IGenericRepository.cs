using System.Linq.Expressions;

namespace Lab08_FabioOrtiz.Repositories;

public interface IGenericRepository<T> where T : class
{
    IQueryable<T> GetAll();
}