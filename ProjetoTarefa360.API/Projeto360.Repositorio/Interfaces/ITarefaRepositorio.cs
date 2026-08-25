using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Interfaces
{
    public interface ITarefaRepositorio
    {
        Task<List<Tarefa>> ListarTarefas(bool ativas);

        Task<Tarefa> ObterTarefaPorId(int id);

        Task<Tarefa> CriarTarefa(Tarefa tarefa);

        Task<Tarefa> AtualizarTarefa(Tarefa tarefa);

        Task<bool> ExcluirTarefa(Tarefa tarefa);

        Task<bool> ConcluirTarefa(int id);
    }
}