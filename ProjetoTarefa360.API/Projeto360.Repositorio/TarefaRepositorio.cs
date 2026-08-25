using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Contexto;
using Projeto360.Repositorio.Interfaces;

namespace Projeto360.Repositorio
{
    public class TarefaRepositorio : BaseRepositorio, ITarefaRepositorio
    {
        public TarefaRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }

        public async Task<Tarefa> AtualizarTarefa(Tarefa tarefa)
        {
            _contexto.Tarefas.Update(tarefa);
            await _contexto.SaveChangesAsync();
            return tarefa;
        }

        public async Task<Tarefa> CriarTarefa(Tarefa tarefa)
        {
            _contexto.Tarefas.Add(tarefa);
            await _contexto.SaveChangesAsync();
            return tarefa;
        }

        public async Task<bool> ExcluirTarefa(Tarefa tarefa)
        {
            tarefa.Deletar();
            _contexto.Tarefas.Update(tarefa);
            await _contexto.SaveChangesAsync();
            return true;
        }

        public async Task<List<Tarefa>> ListarTarefas(bool ativas)
        {
            return await _contexto.Tarefas.Where(t => t.Ativo == ativas).ToListAsync();
        }

        public async Task<Tarefa> ObterTarefaPorId(int id)
        {
            return await _contexto.Tarefas.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<bool> ConcluirTarefa(int id)
        {
            var tarefa = await _contexto.Tarefas.FirstOrDefaultAsync(t => t.Id == id);
            if (tarefa == null)
            {
                return false;
                throw new Exception("Tarefa não encontrada");
            }
            tarefa.Concluir();
            _contexto.Tarefas.Update(tarefa);
            await _contexto.SaveChangesAsync();
            return true;

        }

    }
}