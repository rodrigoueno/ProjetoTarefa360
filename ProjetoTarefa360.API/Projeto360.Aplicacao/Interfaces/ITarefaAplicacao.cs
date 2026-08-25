using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao.Interfaces
{
    public interface ITarefaAplicacao
    {
        Task<List<Tarefa>> ListarTarefas(bool ativos);
        Task<Tarefa> ObterTarefaPorId(int id);
        Task<Tarefa> CriarTarefa(Tarefa tarefa);
        Task<Tarefa> AtualizarTarefa(Tarefa tarefa);
        Task<bool> ExcluirTarefa(int id);
        Task<bool> ConcluirTarefa(int id);
    }
}