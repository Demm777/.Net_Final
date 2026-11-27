using FinalSpring.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalSpring.Data
{
    public class EquipoConfig : IEntityTypeConfiguration<Equipo>
    {
        public void Configure(EntityTypeBuilder<Equipo> builder)
        {
            builder.HasKey(equi => equi.EquipoId);
            builder.Property(equi => equi.EquipoId).UseIdentityColumn().ValueGeneratedOnAdd();

            builder.Property(equi => equi.Codigo).HasMaxLength(10).IsRequired();
            builder.HasIndex(equi => equi.Codigo).IsUnique();

            builder.Property(equi => equi.Marca).HasMaxLength(25).IsRequired();

            builder.Property(equi => equi.Modelo).HasMaxLength(25).IsRequired();

            builder.Property(equi => equi.Tipo).HasMaxLength(25).IsRequired();

            builder.Property(equi => equi.FechaCompra).IsRequired();

            builder.HasOne(equi => equi.Ubicacion).WithMany(ubi => ubi.Equipos)
                .HasForeignKey(equi => equi.UbicacionId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(equi => equi.Proveedor).WithMany(prov => prov.Equipos)
                .HasForeignKey(equi => equi.ProveedorId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
