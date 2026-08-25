using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto360.Dominio.Entidades
{
    public class Historia
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }
        public bool Concluido { get; set; }
        public int ProjetoId { get; set; }
        public Projeto Projeto { get; set; }
        public List<Tarefa> Tarefas { get; set; }

        public Historia()
        {
            Ativo = true;
            Concluido = false;
        }

        public void Deletar()
        {
            Ativo = false;
        }

        public void Restaurar()
        {
            Ativo = true;
        }

        public void Concluir()
        {
            Concluido = true;
        }
    }


}