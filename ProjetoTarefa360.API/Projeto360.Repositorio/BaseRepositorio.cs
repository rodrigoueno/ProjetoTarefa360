using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Repositorio.Contexto;

namespace Projeto360.Repositorio
{
    public abstract class BaseRepositorio
    {
        protected readonly Projeto360Contexto _contexto;

        protected BaseRepositorio (Projeto360Contexto contexto)
        {
            _contexto = contexto;
        }
        
    }
}