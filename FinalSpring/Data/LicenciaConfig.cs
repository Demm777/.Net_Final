using FinalSpring.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalSpring.Data
{
    public class LicenciaConfig : IEntityTypeConfiguration<Licencia>
    {
        public void Configure(EntityTypeBuilder<Licencia> builder)
        {
            builder.HasKey(lic => lic.LicenciaId);
            builder.Property(lic => lic.LicenciaId).UseIdentityColumn().ValueGeneratedOnAdd();

            builder.Property(lic => lic.Codigo).HasMaxLength(10).IsRequired();
            builder.HasIndex(lic => lic.Codigo).IsUnique();

            builder.Property(lic => lic.Nombre).HasMaxLength(50).IsRequired();
            
            builder.Property(lic=>lic.Llave).HasMaxLength(50).IsRequired();
            builder.HasIndex(lic => lic.Llave).IsUnique();

            builder.Property(lic => lic.FechaCompra).IsRequired();

            builder.Property(lic=>lic.FechaVencimiento).IsRequired();

            builder.HasOne(lic=>lic.Equipo).WithMany(equi=>equi.Licencias)
                .HasForeignKey(lic => lic.EquipoId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(lic => lic.Proveedor).WithMany(prov => prov.Licencias)
                .HasForeignKey(lic => lic.ProveedorId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
