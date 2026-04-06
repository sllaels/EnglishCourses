using DAL.EF;
using DAL.Interfaces;
using DAL.RepositoryClasses;
using DAL.UnitOfWorkClass;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DAL.DI
{
    public static class DI
    {
        public static IServiceCollection AddDal(this IServiceCollection services,string connectionString)
        {
            services.AddDbContext<ContextClass>(options => options.UseSqlServer(connectionString));
            services.AddScoped(typeof(IRepository<>),typeof(RepositoryClass<>));
            services.AddScoped<ITestRepository,ClassForTest>();
            services.AddScoped<IUnitOfWork,UnitOfWork>();
            return services;
        }
    }
}
