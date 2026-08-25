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
    public class UsuarioRepositorio : BaseRepositorio, IUsuarioRepositorio
    {
        public UsuarioRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }

        public async Task Atualizar(Usuario usuario)
        {
            _contexto.Usuarios.Update(usuario);
            await _contexto.SaveChangesAsync();
        }

        public async Task<IEnumerable<Usuario>> Listar(bool ativo)
        {
            return await _contexto.Usuarios.Where(u => u.Ativo == ativo).ToListAsync();
        }

        public async Task<Usuario> Obter(int usuarioId)
        {
            return await _contexto.Usuarios.Where(u => u.Id == usuarioId).FirstOrDefaultAsync();
        }

        public async Task<Usuario> ObterPorEmail(string email)
        {
            return await _contexto.Usuarios.Where(u => u.Email == email).Where(u => u.Ativo).FirstOrDefaultAsync();
        }

        public Task<Usuario> ObterPorOtp(int otp)
        {
            return _contexto.Otps
                .Include(o => o.Usuario)
                .Where(o => o.otp == otp)
                .Select(o => o.Usuario)
                .FirstOrDefaultAsync();
        }


        public async Task<int> Salvar(Usuario usuario)
        {
            _contexto.Usuarios.Add(usuario);
            await _contexto.SaveChangesAsync();
            return usuario.Id;
        }

    }
}
