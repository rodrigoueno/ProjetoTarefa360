using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao.Interfaces
{
    public interface IProjetoAplicacao
    {
        Task<int> Criar(Projeto projeto);
        Task Atualizar(Projeto projeto);
        Task Deletar(int projetoId);
        Task<IEnumerable<Projeto>> Listar(bool ativo);
        Task<Projeto> Obter(int projetoId);
        Task<Projeto> ObterPorNome(string nome);
    }
}