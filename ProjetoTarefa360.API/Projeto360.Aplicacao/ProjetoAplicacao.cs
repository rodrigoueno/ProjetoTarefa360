using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Aplicacao.Interfaces;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Interfaces;

namespace Projeto360.Aplicacao
{
    public class ProjetoAplicacao : IProjetoAplicacao
    {
        readonly IProjetoRepositorio _projetoRepositorio;

        public ProjetoAplicacao(IProjetoRepositorio projetoRepositorio)
        {
            _projetoRepositorio = projetoRepositorio;
        }

        public async Task<int> Criar(Projeto projeto)
        {
            if (projeto == null)
            {
                throw new Exception("Projeto não pode ser vazio");
            }
            if (string.IsNullOrEmpty(projeto.Descricao))
            {
                throw new Exception("Descrição não pode ser vazia");
            }
            ValidarInformacoesProjeto(projeto);
            return await _projetoRepositorio.Criar(projeto);
        }


        public async Task Atualizar(Projeto projeto)
        {
            var projetoDominio = await _projetoRepositorio.Obter(projeto.Id);

            if (projetoDominio == null)
            {
                throw new Exception("Projeto não encontrado");
            }
            ValidarInformacoesProjeto(projeto);
            projetoDominio.Nome = projeto.Nome;
            projetoDominio.Descricao = projeto.Descricao;
            await _projetoRepositorio.Atualizar(projetoDominio);
        }
       
        public async Task<Projeto> Obter(int projetoId)
        {
            var projetoDominio = await _projetoRepositorio.Obter(projetoId);
            if (projetoDominio == null)
            {
                throw new Exception("Projeto não encontrado");
            }
            return projetoDominio;
        }

        public async Task Deletar(int projetoId)
        {
            var projetoDominio = await _projetoRepositorio.Obter(projetoId);
            if (projetoDominio == null)
            {
                throw new Exception("Projeto não encontrado");
            }
            projetoDominio.Deletar();
            await _projetoRepositorio.Atualizar(projetoDominio);
        }
        
        public async Task<IEnumerable<Projeto>> Listar(bool ativo)
        {
            return await _projetoRepositorio.Listar(ativo);
        }

        public async Task<Projeto> ObterPorNome(string nome)
        {
            var projetoDominio = await _projetoRepositorio.ObterPorNome(nome);
            if (projetoDominio == null)
            {
                throw new Exception("Projeto não encontrado");
            }
            return projetoDominio;
        }


        #region Util
        private static void ValidarInformacoesProjeto(Projeto projeto)
        {
            if (string.IsNullOrEmpty(projeto.Nome))
            {
                throw new Exception("Nome não pode ser vazio");
            }
            if (string.IsNullOrEmpty(projeto.Descricao))
            {
                throw new Exception("Descrição não pode ser vazio");
            }
        }
        #endregion



    }
}