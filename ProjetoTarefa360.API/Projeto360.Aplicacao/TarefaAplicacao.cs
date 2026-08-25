using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Aplicacao.Interfaces;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Interfaces;

namespace Projeto360.Aplicacao
{
    public class TarefaAplicacao : ITarefaAplicacao
    {
        readonly ITarefaRepositorio _tarefaRepositorio;

        public TarefaAplicacao(ITarefaRepositorio tarefaRepositorio)
        {
            _tarefaRepositorio = tarefaRepositorio;
        }

        public async Task<Tarefa> AtualizarTarefa(Tarefa tarefa)
        {
            var tarefaExistente = await _tarefaRepositorio.ObterTarefaPorId(tarefa.Id);
            if (tarefaExistente == null)
            {
                throw new Exception("Tarefa não encontrada");
            }
            if (string.IsNullOrEmpty(tarefa.Descricao) || tarefa.HistoriaId <= 0 || tarefa.UsuarioId <= 0 || tarefa.SprintId <= 0 || tarefa.ProjetoId <= 0)
            {
                throw new ArgumentException("Dados Invalidos.");
            }
            tarefaExistente.Nome = tarefa.Nome;
            tarefaExistente.Descricao = tarefa.Descricao;
            tarefaExistente.TipoTarefaId = tarefa.TipoTarefaId;
            tarefaExistente.HistoriaId = tarefa.HistoriaId;
            tarefaExistente.UsuarioId = tarefa.UsuarioId;
            tarefaExistente.SprintId = tarefa.SprintId;
            tarefaExistente.ProjetoId = tarefa.ProjetoId;
            return await _tarefaRepositorio.AtualizarTarefa(tarefaExistente);
        }

        public async Task<Tarefa> CriarTarefa(Tarefa tarefa)
        {
            if (tarefa == null || string.IsNullOrEmpty(tarefa.Descricao) || tarefa.HistoriaId <= 0 || tarefa.UsuarioId <= 0 || tarefa.SprintId <= 0 || tarefa.ProjetoId <= 0)
            {
                throw new ArgumentException("Dados Invalidos.");
            }
            return await _tarefaRepositorio.CriarTarefa(tarefa);
        }

        public async Task<bool> ExcluirTarefa(int id)
        {
            var tarefa = await _tarefaRepositorio.ObterTarefaPorId(id);
            if (tarefa == null)
            {
                throw new Exception("Tarefa não encontrada");
            }
            return await _tarefaRepositorio.ExcluirTarefa(tarefa);
        }

        public Task<List<Tarefa>> ListarTarefas(bool ativos)
        {
            return _tarefaRepositorio.ListarTarefas(ativos);
        }

        public Task<Tarefa> ObterTarefaPorId(int id)
        {
            var Tarefa = _tarefaRepositorio.ObterTarefaPorId(id);
            if (Tarefa == null)            {
                throw new Exception("Tarefa não encontrada");
            }
            return Tarefa;
        }

        public async Task<bool> ConcluirTarefa(int id)
        {
            var tarefa = await _tarefaRepositorio.ObterTarefaPorId(id);
            if (tarefa == null)
            {
                throw new Exception("Tarefa não encontrada");
            }
            return await _tarefaRepositorio.ConcluirTarefa(tarefa.Id);
        }
    }
}