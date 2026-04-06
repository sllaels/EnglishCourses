using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DAL.Interfaces
{
   public interface IRepository<T> where T : class
    {
         Task<T> GetByIdAsync(int id);
      Task<T> GetByStringIdAsync(string id);
        Task<IEnumerable<T>> GetAllAsync();
        Task Delete( T entity);
        Task Update(T entity);
        Task CreateAsync(T entity);
       Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
        IQueryable<T> GetAsQueryable();
    }
}
