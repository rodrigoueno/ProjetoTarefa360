using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
       public class TarefaConfiguracoes : IEntityTypeConfiguration<Tarefa>
       {
              public void Configure(EntityTypeBuilder<Tarefa> builder)
              {
                     builder.ToTable("Tarefa");
                     builder.HasKey(t => t.Id);
                     builder.Property(t => t.Nome).IsRequired().HasMaxLength(100);
                     builder.Property(t => t.Descricao).HasMaxLength(500).IsRequired(false);
                     builder.Property(t => t.TipoTarefaId).IsRequired();
                     builder.Property(t => t.UsuarioId).IsRequired();
                     builder.Property(t => t.SprintId).IsRequired();
                     builder.Property(t => t.HistoriaId).IsRequired();
                     builder.Property(t => t.Ativo).IsRequired();
                     builder.Property(t => t.Concluida).IsRequired();
                     builder.Property(t => t.DataConclusao).IsRequired(false);

                     builder.HasOne(t => t.Usuario)
                         .WithMany(u => u.Tarefas)
                         .HasForeignKey(t => t.UsuarioId)
                         .OnDelete(DeleteBehavior.NoAction);

                     builder.HasOne(t => t.Sprint)
                         .WithMany(s => s.Tarefas)
                         .HasForeignKey(t => t.SprintId)
                         .OnDelete(DeleteBehavior.NoAction);

                     builder.HasOne(t => t.Historia)
                         .WithMany(h => h.Tarefas)
                         .HasForeignKey(t => t.HistoriaId)
                         .OnDelete(DeleteBehavior.NoAction);

                     builder.HasOne(t => t.Projeto)
                         .WithMany(p => p.Tarefas)
                         .HasForeignKey(t => t.ProjetoId)
                         .OnDelete(DeleteBehavior.NoAction);

              }
       }
}
