using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Data.SqlServer
{
    public class CarServiceDbContextFactory : IDesignTimeDbContextFactory<CarServiceDbContext>
    {
        public CarServiceDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.database.json")
                .Build();
            return CreateDbContext(configuration);
        }
        public CarServiceDbContext CreateDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            var optionsBuilder = new DbContextOptionsBuilder<CarServiceDbContext > ();
            optionsBuilder.UseSqlServer(connectionString);
            return new CarServiceDbContext(optionsBuilder.Options);
        }
    }
}
