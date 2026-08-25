using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Enumeradores;

namespace Projeto360.Dominio.Entidades
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int TipoTarefaId { get; set; }
        public int UsuarioId { get; set; }
        public int SprintId { get; set; }
        public int HistoriaId { get; set; }

        public int ProjetoId { get; set; }
        public bool Ativo { get; set; }

        public bool Concluida { get; set; }

        public Projeto Projeto { get; set; }

        public Usuario Usuario { get; set; }
        
        public Sprint Sprint { get; set; }
        public Historia Historia { get; set; }

        public DateTime? DataConclusao { get; set; }

        public Tarefa()
        {
            Concluida = false;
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

        public void Concluir()
        {
            Concluida = true;
            DataConclusao = DateTime.Now;
        }
        public void RestaurarConcluir()
        {
            Concluida = false;
        }
    }
}