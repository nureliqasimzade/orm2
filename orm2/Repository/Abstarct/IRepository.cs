using System.Linq.Expressions;

namespace orm2.Repository.Abstract
{
    public interface IRepository<T>
    {
        T? Get(int id);
        T? Get(Expression<Func<T, bool>> exp);
        IEnumerable<T> GetAll();
        IEnumerable<T> GetByFilter(Expression<Func<T, bool>> exp);
        T Add(T obj);
        T Update(T obj);
        bool Delete(T obj);
        bool SaveChanges();
    }
}