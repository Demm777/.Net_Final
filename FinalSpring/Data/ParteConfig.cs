using FinalSpring.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;

namespace FinalSpring.Data
{
    public class ParteConfig : IEntityTypeConfiguration<Parte>
    {
        public void Configure(EntityTypeBuilder<Parte> builder)
        {
            builder.HasKey(par => par.ParteId);
            builder.Property(par => par.ParteId).UseIdentityColumn().ValueGeneratedOnAdd();

            builder.Property(par => par.Codigo).HasMaxLength(10).IsRequired();
            builder.HasIndex(par => par.Codigo).IsUnique();

            builder.Property(par => par.Nombre).HasMaxLength(50).IsRequired();

            builder.Property(par => par.Marca).HasMaxLength(50).IsRequired();

            builder.Property(par => par.FechaCompra).IsRequired();

            builder.Property(par => par.Garantia).IsRequired();

            builder.HasOne(par => par.Equipo).WithMany(equi => equi.Partes)
                .HasForeignKey(par => par.EquipoId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(par=>par.Proveedor).WithMany(prov=>prov.Partes)
                .HasForeignKey(par=>par.ProveedorId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
