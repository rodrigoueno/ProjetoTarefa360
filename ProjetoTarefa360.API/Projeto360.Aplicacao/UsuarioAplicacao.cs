using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Aplicacao.Interfaces;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Interfaces;

namespace Projeto360.Aplicacao
{
    public class UsuarioAplicacao : IUsuarioAplicacao
    {
        readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioAplicacao(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }
        
        public async Task<int> Criar(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new Exception("Usúario não pode ser vazio");
            }
            if (string.IsNullOrEmpty(usuario.Senha))
            {
                throw new Exception("Senha não pode ser vazia");
            }
            if (await _usuarioRepositorio.ObterPorEmail(usuario.Email) != null)
            {
                throw new Exception("Email já cadastrado");
            }
            
            ValidarInformacoesUsuario(usuario);
            
            return await _usuarioRepositorio.Salvar(usuario);
        }


        public async Task Atualizar(Usuario usuario)
        {
            var usuarioDominio = await _usuarioRepositorio.Obter(usuario.Id);

            if (usuarioDominio == null)
            {
                throw new Exception("Usúario não encontrado");
            }
            ValidarInformacoesUsuario(usuario);
            usuarioDominio.Nome = usuario.Nome;
            usuarioDominio.Email = usuario.Email;
            usuarioDominio.Tipo = usuario.Tipo;
            await _usuarioRepositorio.Atualizar(usuarioDominio);
        }
        public async Task AtualizarSenha(Usuario usuario, string senhaAntiga)
        {
            var usuarioDominio = await _usuarioRepositorio.Obter(usuario.Id);

            if (usuarioDominio == null)
            {
                throw new Exception("Usúario não encontrado");
            }
            if (usuarioDominio.Senha == senhaAntiga)
            {
                throw new Exception("Senha antiga inválida");
            }
            usuarioDominio.Senha = usuario.Senha;
            await _usuarioRepositorio.Atualizar(usuarioDominio);
        }
        public async Task<Usuario> Obter(int usuarioId)
        {
            var usuarioDominio = await _usuarioRepositorio.Obter(usuarioId);
            if (usuarioDominio == null)
            {
                throw new Exception("Usúario não encontrado");
            }
            return usuarioDominio;
        }

        public async Task Deletar(int usuarioId)
        {
            var usuarioDominio = await _usuarioRepositorio.Obter(usuarioId);
            if (usuarioDominio == null)
            {
                throw new Exception("Usúario não encontrado");
            }
            usuarioDominio.Deletar();
            await _usuarioRepositorio.Atualizar(usuarioDominio);
        }
        public async Task Restaurar(int usuarioId)
        {
            var usuarioDominio = await _usuarioRepositorio.Obter(usuarioId);
            if (usuarioDominio == null)
            {
                throw new Exception("Usúario não encontrado");
            }
            usuarioDominio.Restaurar();
            await _usuarioRepositorio.Atualizar(usuarioDominio);
        }
        public async Task<IEnumerable<Usuario>> Listar(bool ativo)
        {
            return await _usuarioRepositorio.Listar(ativo);
        }

        public async Task<Usuario> ObterPorEmail(string email)
        {
            var usuarioDominio = await _usuarioRepositorio.ObterPorEmail(email);
            if (usuarioDominio == null)
            {
                throw new Exception("Email não encontrado");
            }
            return usuarioDominio;
        }

        public async Task<Usuario> ObterPorOtp(int otp)
        {
            var usuarioDominio = await _usuarioRepositorio.ObterPorOtp(otp);
            if (usuarioDominio == null)
            {
                throw new Exception("OTP inválido ou expirado");
            }
            return usuarioDominio;
        }


        #region Util
        private static void ValidarInformacoesUsuario(Usuario usuario)
        {
            if (string.IsNullOrEmpty(usuario.Nome))
            {
                throw new Exception("Nome não pode ser vazio");
            }
            if (string.IsNullOrEmpty(usuario.Email))
            {
                throw new Exception("Email não pode ser vazio");
            }
        }
        #endregion



    }
}