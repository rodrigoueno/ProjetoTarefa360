using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Aplicacao.Interfaces;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Interfaces;

namespace Projeto360.Aplicacao
{
    public class SprintAplicacao : ISprintAplicacao
    {
        readonly ISprintRepositorio _sprintRepositorio;

        public SprintAplicacao(ISprintRepositorio sprintRepositorio)
        {
            _sprintRepositorio = sprintRepositorio;
        }

        public async Task<Sprint> AtualizarSprint(Sprint sprint)
        {
            var sprintExistente = await _sprintRepositorio.ObterSprintPorId(sprint.Id);
            if (sprintExistente == null)
            {
                throw new Exception("Sprint não encontrada");
            }
            if (string.IsNullOrEmpty(sprint.Nome) || sprint.DataInicio == DateTime.MinValue || sprint.DataFim == DateTime.MinValue || sprint.ProjetoId <= 0)
            {
                throw new ArgumentException("Dados Invalidos.");
            }
            sprintExistente.Nome = sprint.Nome;
            sprintExistente.DataInicio = sprint.DataInicio;
            sprintExistente.DataFim = sprint.DataFim;
            sprintExistente.ProjetoId = sprint.ProjetoId;
            return await _sprintRepositorio.AtualizarSprint(sprintExistente);
        }

        public async Task<Sprint> CriarSprint(Sprint sprint)
        {
            if (sprint == null || string.IsNullOrEmpty(sprint.Nome) || sprint.DataInicio == DateTime.MinValue || sprint.DataFim == DateTime.MinValue || sprint.ProjetoId <= 0)
            {
                throw new ArgumentException("Dados Invalidos.");
            }
            return await _sprintRepositorio.CriarSprint(sprint);
        }

        public async Task<bool> ExcluirSprint(int id)
        {
            var sprint = await _sprintRepositorio.ObterSprintPorId(id);
            if (sprint == null)
            {
                throw new Exception("Sprint não encontrada");
            }
            return await _sprintRepositorio.ExcluirSprint(sprint);
        }

        public Task<List<Sprint>> ListarSprints(bool ativos)
        {
            return _sprintRepositorio.ListarSprints(ativos);
        }

        public Task<Sprint> ObterSprintPorId(int id)
        {
            var Sprint = _sprintRepositorio.ObterSprintPorId(id);
            if (Sprint == null)
            {
                throw new Exception("Sprint não encontrada");
            }
            return Sprint;
        }
    }
}