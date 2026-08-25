using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Interfaces
{
    public interface IHistoriaRepositorio
    {
        Task<int> Salvar(Historia historias);

        Task Atualizar(Historia historias);

        Task<Historia> Obter(int historiaId);

        

        public Task<IEnumerable<Historia>> ListarHistoria(bool ativo);

    }
}