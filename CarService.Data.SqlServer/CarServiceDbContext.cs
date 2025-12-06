using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CarService.Domain;


namespace CarService.Data.SqlServer
{
    public class CarServiceDbContext : DbContext
    {
        public CarServiceDbContext(DbContextOptions<CarServiceDbContext> options) : base(options)
        {
        }
        public DbSet<RepairApplication> RepairApplications { get; set; }
        public DbSet<AutoMechanic> AutoMechanics { get; set; }
    }
}
