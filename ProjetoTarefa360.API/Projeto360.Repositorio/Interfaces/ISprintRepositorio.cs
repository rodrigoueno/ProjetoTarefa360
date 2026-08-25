using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Interfaces
{
    public interface ISprintRepositorio
    {
        Task<List<Sprint>> ListarSprints(bool ativos);

        Task<Sprint> ObterSprintPorId(int id);

        Task<Sprint> CriarSprint(Sprint sprint);

        Task<Sprint> AtualizarSprint(Sprint sprint);

        Task<bool> ExcluirSprint(Sprint sprint);

    }
}