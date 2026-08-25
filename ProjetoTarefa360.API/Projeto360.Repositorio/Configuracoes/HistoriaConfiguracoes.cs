using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
    public class HistoriaConfiguracoes : IEntityTypeConfiguration<Historia>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Historia> builder)
        {
            builder.ToTable("Historias");
            builder.HasKey(h => h.Id);
            builder.Property(h => h.Nome).IsRequired().HasMaxLength(100);
            builder.Property(h => h.Descricao).HasMaxLength(500).IsRequired(false);
            builder.Property(h => h.Ativo).IsRequired();
            builder.Property(h => h.Concluido).IsRequired();
            builder.Property(h => h.ProjetoId).IsRequired();

            builder.HasOne(h => h.Projeto)
                   .WithMany(p => p.Historias)
                   .HasForeignKey(h => h.ProjetoId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}