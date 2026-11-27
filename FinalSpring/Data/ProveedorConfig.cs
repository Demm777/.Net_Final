using FinalSpring.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalSpring.Data
{
    public class ProveedorConfig : IEntityTypeConfiguration<Proveedor>
    {
        public void Configure(EntityTypeBuilder<Proveedor> builder)
        {
            builder.HasKey(prov => prov.ProveedorId);
            builder.Property(prov => prov.ProveedorId).UseIdentityColumn().ValueGeneratedOnAdd();

            builder.Property(prov => prov.Nit).HasMaxLength(10).IsRequired();
            builder.HasIndex(prov => prov.Nit).IsUnique();

            builder.Property(prov => prov.RazonSocial).HasMaxLength(50).IsRequired();

            builder.Property(prov => prov.Direccion).HasMaxLength(50).IsRequired();

            builder.Property(prov=>prov.Telefono).HasMaxLength(20).IsRequired();
        }
    }
}
