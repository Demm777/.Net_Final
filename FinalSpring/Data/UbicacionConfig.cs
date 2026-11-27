using FinalSpring.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalSpring.Data
{
    public class UbicacionConfig : IEntityTypeConfiguration<Ubicacion>
    {
        public void Configure(EntityTypeBuilder<Ubicacion> builder)
        {
            builder.HasKey(ubi => ubi.UbicacionId);
            builder.Property(ubi => ubi.UbicacionId).UseIdentityColumn().ValueGeneratedOnAdd();

            builder.Property(ubi => ubi.Codigo).HasMaxLength(10).IsRequired();
            builder.HasIndex(ubi => ubi.Codigo).IsUnique();

            builder.Property(ubi => ubi.Nombre).HasMaxLength(50).IsRequired();

            builder.HasOne(ubi => ubi.Encargado).WithMany(enc => enc.Ubicaciones)
                .HasForeignKey(ubi => ubi.EncargadoId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
