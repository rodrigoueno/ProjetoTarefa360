using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto360.Dominio.Entidades
{
    public class Sprint
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public bool Ativo { get; set; }
        public int ProjetoId { get; set; }
        public Projeto Projeto { get; set; }
        public List<Tarefa> Tarefas { get; set; }

        public Sprint()
        {
            Tarefas = new List<Tarefa>();
            Ativo = true;
        }

        public void Deletar()
        {
            Ativo = false;
        }

        public void Restaurar()
        {
            Ativo = true;
        }
    }
}