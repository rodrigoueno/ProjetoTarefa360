using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
    public class SprintConfiguracoes : IEntityTypeConfiguration<Sprint>
    {
        public void Configure(EntityTypeBuilder<Sprint> builder)
        {
            builder.ToTable("Sprints");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Nome).IsRequired().HasMaxLength(100);
            builder.Property(s => s.DataInicio).IsRequired();
            builder.Property(s => s.DataFim).IsRequired();
            builder.Property(s => s.Ativo).IsRequired();
            builder.Property(s => s.ProjetoId).IsRequired();

            builder.HasOne(s => s.Projeto)
                   .WithMany(p => p.Sprints)
                   .HasForeignKey(s => s.ProjetoId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}