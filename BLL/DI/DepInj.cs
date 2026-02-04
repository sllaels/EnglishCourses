using BLL.Interfaces;
using BLL.Services;
using DAL.DI;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;

namespace BLL.DI
{
    public static class DepInj
    {
        public static IServiceCollection AddBllService(this IServiceCollection services, string connectionString)
        {
            services.AddDal(connectionString);
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            services.AddScoped<ICourseSirvice,CourseService>();
            return services;
        }
    }
}
