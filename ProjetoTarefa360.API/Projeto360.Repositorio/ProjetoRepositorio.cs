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
    public class ProjetoRepositorio : BaseRepositorio, IProjetoRepositorio
    {
        public ProjetoRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }

        public async Task<int> Criar(Projeto projeto)
        {
            _contexto.Projetos.Add(projeto);
            await _contexto.SaveChangesAsync();
            return projeto.Id;
        }

        public async Task Atualizar(Projeto projeto)
        {
            _contexto.Projetos.Update(projeto);
            await _contexto.SaveChangesAsync();
        }

        public async Task<Projeto> Obter(int projetoId)
        {
            return await _contexto.Projetos.Where(p => p.Id == projetoId).FirstOrDefaultAsync();
        }

        public async Task<Projeto> ObterPorNome(string nome)
        {
            return await _contexto.Projetos.Where(p => p.Nome == nome).Where(p => p.Ativo).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Projeto>> Listar(bool ativo)
        {
            return await _contexto.Projetos.Where(p => p.Ativo == ativo).ToListAsync();
        }
    }
}