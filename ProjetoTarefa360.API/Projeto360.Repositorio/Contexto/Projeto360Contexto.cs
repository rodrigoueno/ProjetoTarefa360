using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Configuracoes;

namespace Projeto360.Repositorio.Contexto
{
    public class Projeto360Contexto : DbContext
    {
        private readonly DbContextOptions _options;
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Projeto> Projetos { get; set; }
         public DbSet<Sprint> Sprints { get; set; }
        public DbSet<Historia> Historias { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Otp> Otps { get; set; }

        public Projeto360Contexto()
        {

        }
        public Projeto360Contexto(DbContextOptions<Projeto360Contexto> options) : base(options)
        {
            _options = options;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (_options == null)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-58UEHOH\\SQLEXPRESS01;Database=tarefa3601;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioConfiguracoes());
            modelBuilder.ApplyConfiguration(new ProjetoConfiguracoes());
            modelBuilder.ApplyConfiguration(new SprintConfiguracoes());
            modelBuilder.ApplyConfiguration(new HistoriaConfiguracoes());
            modelBuilder.ApplyConfiguration(new TarefaConfiguracoes());
            modelBuilder.ApplyConfiguration(new OtpConfiguracoes());
        }
    }
}
