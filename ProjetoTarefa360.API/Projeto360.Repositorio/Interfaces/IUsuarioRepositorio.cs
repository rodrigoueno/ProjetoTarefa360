using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Task<int> Salvar(Usuario usuario);
        Task Atualizar(Usuario usuario);
        Task<Usuario> Obter(int usuarioId);
        Task<Usuario> ObterPorEmail(string email);
        Task<IEnumerable<Usuario>> Listar(bool ativo);

        Task<Usuario> ObterPorOtp(int otp);
    }
}