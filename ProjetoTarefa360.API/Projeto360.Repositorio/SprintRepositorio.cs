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
    public class SprintRepositorio : BaseRepositorio, ISprintRepositorio
    {
        public SprintRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }

        public async Task<Sprint> AtualizarSprint(Sprint sprint)
        {
            _contexto.Sprints.Update(sprint);
            await _contexto.SaveChangesAsync();
            return sprint;
        }

        public async Task<Sprint> CriarSprint(Sprint sprint)
        {
            _contexto.Sprints.Add(sprint);
            await _contexto.SaveChangesAsync();
            return sprint;
        }

        public async Task<bool> ExcluirSprint(Sprint sprint)
        {
            sprint.Deletar();
            _contexto.Sprints.Update(sprint);
            await _contexto.SaveChangesAsync();
            return true;
        }

        public async Task<List<Sprint>> ListarSprints(bool ativos)
        {
            return await _contexto.Sprints.Where(s => s.Ativo == ativos).ToListAsync();
        }

        public async Task<Sprint> ObterSprintPorId(int id)
        {
            return await _contexto.Sprints.FirstOrDefaultAsync(s => s.Id == id);
        }

    }
}