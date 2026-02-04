using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF
{
    public class ContextFactory: IDesignTimeDbContextFactory<ContextClass>
    {
        public ContextClass CreateDbContext(string[] args)
        {
            var basePath = "D:\\3 курс 1 сем\\с#\\EnglishCourse\\EnglishCourse\\appsettings.json";
            var builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory());
            builder.AddJsonFile(basePath);
            var config = builder.Build();
            string connectionString = config.GetConnectionString("DefaultConnection");
            var optionsBuilder = new DbContextOptionsBuilder<ContextClass>();
            DbContextOptions<ContextClass> options = optionsBuilder.UseSqlServer(connectionString).Options;
            return new ContextClass(optionsBuilder.Options);

        }
    }
}
