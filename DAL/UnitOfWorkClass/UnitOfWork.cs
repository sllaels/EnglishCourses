using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using DAL.RepositoryClasses;
using System.Collections.Generic;
using DAL.EF;

namespace DAL.UnitOfWorkClass
{
    public class UnitOfWork: IUnitOfWork
    {
        protected ContextClass _dbContext;
        protected Dictionary<Type, object> _repository=new();

        public UnitOfWork(ContextClass dbContext)
        {
            _dbContext = dbContext;
        }
        public IRepository<T> Repository<T>() where T : class
        {
            var type=typeof(T);
            if(!_repository.ContainsKey(type))
            {
                _repository[type] = new RepositoryClass<T>(_dbContext);
            }
            return (IRepository<T>)_repository[type];
        }
        public async Task SaveChangesAsync()
        {
           await _dbContext.SaveChangesAsync();
        }
    }
}
