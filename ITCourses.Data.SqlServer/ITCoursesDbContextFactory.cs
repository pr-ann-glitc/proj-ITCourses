
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ITCourses.Data.SqlServer
{
    public class ITCoursesDbContextFactory : IDesignTimeDbContextFactory<ITCoursesDbContext>
    {
        public ITCoursesDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.database.json")
            .Build();
            return CreateDbContext(configuration);
        }
        public ITCoursesDbContext CreateDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            var optionsBuilder = new DbContextOptionsBuilder<ITCoursesDbContext>();
            optionsBuilder.UseSqlServer(connectionString);
            return new ITCoursesDbContext(optionsBuilder.Options);
        }
    }
}
