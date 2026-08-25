using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao.Interfaces
{
    public interface IHistoriaAplicacao
    {
        Task<int> CriarHistoria(Historia historia);
        Task Atualizar(Historia historia);
        
        Task Deletar(int historiaId);
        Task Concluir(int historiaId);
        Task <IEnumerable<Historia>> Listar (bool ativo);

        Task <Historia> Obter (int historiaId);
        

    }
}