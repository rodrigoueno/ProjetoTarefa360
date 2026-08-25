using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
    public class OtpConfiguracoes : IEntityTypeConfiguration<Otp>
    {
        public void Configure(EntityTypeBuilder<Otp> builder)
        {
            builder.ToTable("Otps");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.usuarioId).IsRequired();
            builder.Property(o => o.otp).IsRequired();
            builder.Property(o => o.dataExpiracao).IsRequired();
            builder.Property(o => o.Utilizado).IsRequired();

            builder.HasOne(o => o.Usuario)
                   .WithMany(u => u.Otps)
                   .HasForeignKey(o => o.usuarioId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}