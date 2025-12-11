
using Microsoft.EntityFrameworkCore;

namespace ControlProyectos.Modelos
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Tarea> Tareas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=ProyectosBD;User Id=sa;Password=123;TrustServerCertificate=True;"
            );
        }
    }
}
