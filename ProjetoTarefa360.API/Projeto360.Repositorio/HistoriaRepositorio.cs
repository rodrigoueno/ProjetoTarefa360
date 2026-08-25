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
    public class HistoriaRepositorio : BaseRepositorio, IHistoriaRepositorio
    {
        public HistoriaRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }

        public async Task Atualizar(Historia historia)
        {
            _contexto.Historias.Update(historia);
            await _contexto.SaveChangesAsync();
        }

        public async Task<IEnumerable<Historia>> ListarHistoria(bool ativo)
        {
            return await _contexto.Historias.Where(h => h.Ativo == ativo).ToListAsync();
        }

        public async Task<Historia> Obter(int historiaId)
        {
            return await _contexto.Historias.Where(u => u.Id == historiaId).FirstOrDefaultAsync();
        }
       

        public async Task<int> Salvar(Historia historia)
        {
            _contexto.Historias.Add(historia);
            await _contexto.SaveChangesAsync();
            return historia.Id;
        }


    }
}