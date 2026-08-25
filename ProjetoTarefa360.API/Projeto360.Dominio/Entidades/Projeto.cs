using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Enumeradores;

namespace Projeto360.Dominio.Entidades
{
    public class Projeto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }

        public List<Sprint> Sprints { get; set; }
        public List<Historia> Historias { get; set; }
        public List<Tarefa> Tarefas { get; set; } = new List<Tarefa>();

        public Projeto()
        {
            Ativo = true;
        }

        public void Deletar()
        {
            Ativo = false;
        }
    }
}