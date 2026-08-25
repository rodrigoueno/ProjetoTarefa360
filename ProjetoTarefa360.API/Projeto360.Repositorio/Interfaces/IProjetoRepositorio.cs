using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Interfaces
{
    public interface IProjetoRepositorio
    {
        Task<int> Criar(Projeto projeto);
        Task Atualizar(Projeto projeto);
        Task<Projeto> Obter(int projetoId);
        Task<Projeto> ObterPorNome(string nome);
        public Task<IEnumerable<Projeto>> Listar(bool ativo);
    }
}