using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Aplicacao.Interfaces;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio;
using Projeto360.Repositorio.Interfaces;

namespace Projeto360.Aplicacao
{

    public class HistoriaAplicacao : IHistoriaAplicacao
    {
        readonly IHistoriaRepositorio _historiaRepositorio;
        readonly IProjetoRepositorio _projetoRepositorio;

        public HistoriaAplicacao(IHistoriaRepositorio historiaRepositorio, IProjetoRepositorio projetoREpositorio)
        {
            _historiaRepositorio = historiaRepositorio;
            _projetoRepositorio = projetoREpositorio;
        }

        public async Task Atualizar(Historia historia)
        {
            var historiaDominio = await _historiaRepositorio.Obter(historia.Id);

            if (historiaDominio == null)
            {
                throw new Exception("História não encontrada");
            }

            ValidarInformacoesHistoria(historia);
            historiaDominio.Nome = historia.Nome;
            historiaDominio.Descricao = historia.Descricao;

            await _historiaRepositorio.Atualizar(historiaDominio);
        }

        public async Task<int> CriarHistoria(Historia historia)
        {
            var projeto = await _projetoRepositorio.Obter(historia.ProjetoId);

            if (projeto == null)
            {
               throw new Exception("Projeto informado não existe");
            }

            if (historia == null)
            {
                throw new Exception("Historia não pode ser vazia");
            }

            ValidarInformacoesHistoria(historia);
            return await _historiaRepositorio.Salvar(historia);


        }

        public async Task Deletar(int historiaId)
        {
            var historiaDominio = await _historiaRepositorio.Obter(historiaId);

            if (historiaDominio == null)
            {
                throw new Exception("História não encontrada");
            }

            historiaDominio.Deletar();
            await _historiaRepositorio.Atualizar(historiaDominio);
        }

        public async Task<IEnumerable<Historia>> Listar(bool ativo)
        {
            return await _historiaRepositorio.ListarHistoria(ativo);
        }

        public async Task<Historia> Obter(int historiaId)
        {
            var historiaDominio = await _historiaRepositorio.Obter(historiaId);
            if (historiaDominio == null)
            {
                throw new Exception("História não encontrada");
            }
            return historiaDominio;
        }

        public async Task Concluir(int historiaId)
        {
            var historiaDominio = await _historiaRepositorio.Obter(historiaId);
            if (historiaDominio == null)
            {
                throw new Exception("História não encontrada");
            }

            historiaDominio.Concluir();
            historiaDominio.Ativo = false;

            await _historiaRepositorio.Atualizar(historiaDominio);


        }


        #region Util
        private static void ValidarInformacoesHistoria(Historia historia)
        {
            if (string.IsNullOrEmpty(historia.Nome))
            {
                throw new Exception("Titulo não pode ser vazio");
            }
            if (string.IsNullOrEmpty(historia.Descricao))
            {
                throw new Exception("Descrição não pode ser vazio");
            }
        }
        #endregion






    }


}