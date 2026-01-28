using Microsoft.EntityFrameworkCore;
using ApiVehiculo.Models;

namespace ApiVehiculo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Vehiculo> Vehiculos { get; set; }
    }
}