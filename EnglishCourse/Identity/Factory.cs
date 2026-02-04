using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
namespace EnglishCourse.Identity
{
    public class Factory:IDesignTimeDbContextFactory<IdentityContext>
    {
        public IdentityContext CreateDbContext(string[] args)
        {
            var bath = "D:\\3 курс 1 сем\\с#\\EnglishCourse\\EnglishCourse\\appsettings.json";
            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile(bath).Build();
            var connectionString = config.GetConnectionString("DefaultConnection");
            var builder = new DbContextOptionsBuilder<IdentityContext>();
            builder.UseSqlServer(connectionString);
            return new IdentityContext(builder.Options);

        }
    }
}
