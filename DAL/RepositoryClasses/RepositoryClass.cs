using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DAL.RepositoryClasses
{
    public class  RepositoryClass<T>:IRepository<T> where T : class
    {
        protected DbContext _context;
        protected DbSet<T> _set;

        public RepositoryClass(DbContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id)=>_set.Find( id);
        public async Task<T> GetByStringIdAsync(string id) => await _set.FindAsync(id);
        public async Task<T?> GetAsync(Expression<Func<T,bool>> predicate)=> await _set.FirstOrDefaultAsync(predicate);
        public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
        public async Task Delete(T entity) => _set.Remove(entity);
        public async Task Update(T entity)=>_set.Update(entity);
        public async Task CreateAsync(T entity) => await _set.AddAsync(entity);
       public IQueryable<T> GetAsQueryable() => _set.AsQueryable();
    }
}
