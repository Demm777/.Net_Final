using FinalSpring.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Data
{
    public class FinalSpringContext : IdentityDbContext<ApplicationUser>
    {
        //constructor
        public FinalSpringContext(DbContextOptions<FinalSpringContext> options)
            : base(options) { } 

        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Encargado> Encargados { get; set; }
        public DbSet<Ubicacion> Ubicaciones { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Parte> Partes { get; set; }
        public DbSet<Licencia> Licencias { get; set; }
 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Insertar entidades del Membership
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ProveedorConfig());
            modelBuilder.ApplyConfiguration(new EncargadosConfig());
            modelBuilder.ApplyConfiguration(new UbicacionConfig());
            modelBuilder.ApplyConfiguration(new EquipoConfig());
            modelBuilder.ApplyConfiguration(new ParteConfig());
            modelBuilder.ApplyConfiguration(new LicenciaConfig());
        }
    }

}
