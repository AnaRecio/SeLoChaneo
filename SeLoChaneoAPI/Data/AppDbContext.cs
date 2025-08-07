using Microsoft.EntityFrameworkCore;
using SeLoChaneoAPI.Models;

namespace SeLoChaneoAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Lavado> Lavados { get; set; }
        public DbSet<Reporte> Reportes { get; set; }
    }
}
