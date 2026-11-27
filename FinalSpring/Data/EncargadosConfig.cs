using FinalSpring.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalSpring.Data
{
    public class EncargadosConfig : IEntityTypeConfiguration<Encargado>
    {
        public void Configure(EntityTypeBuilder<Encargado> builder)
        {
            builder.HasKey(enc => enc.EncargadoId);
            builder.Property(enc => enc.EncargadoId).UseIdentityColumn().ValueGeneratedOnAdd();

            builder.Property(enc=>enc.Documento).HasMaxLength(15).IsRequired();
            builder.HasIndex(enc=> enc.Documento).IsUnique();

            builder.Property(enc => enc.Nombres).HasMaxLength(50).IsRequired();

            builder.Property(enc => enc.Apellidos).HasMaxLength(50).IsRequired();

            builder.Property(enc => enc.Celular).HasMaxLength(10).IsRequired();

            builder.Property(enc => enc.Correo).HasMaxLength(50).IsRequired();
            builder.HasIndex(enc => enc.Correo).IsUnique();
        }
    }
}
