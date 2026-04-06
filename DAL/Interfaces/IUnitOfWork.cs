using DAL.RepositoryClasses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Interfaces
{
   public interface IUnitOfWork
    {
        public IRepository<T> Repository<T>() where T : class;

        public Task SaveChangesAsync();
    }
}
