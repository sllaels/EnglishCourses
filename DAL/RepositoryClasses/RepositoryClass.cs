using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        public async Task<T> GetByIdAsync(int id)=>_set.Find( id);
        public async Task<T> GetByStringIdAsync(string id) => _set.Find(id);
        public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
        public async Task Delete(T entity) => _set.Remove(entity);
        public async Task Update(T entity)=>_set.Update(entity);
        public async Task CreateAsync(T entity) => await _set.AddAsync(entity);
    }
}
