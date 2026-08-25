using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Aplicacao.Interfaces;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Interfaces;

namespace Projeto360.Aplicacao
{
    public class OtpAplicacao : IOtpAplicacao
    {
        private readonly IOtpRepositorio _otpRepositorio;
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public OtpAplicacao(IOtpRepositorio otpRepositorio, IUsuarioRepositorio usuarioRepositorio)
        {
            _otpRepositorio = otpRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }

        public Task<int> CriacaoOtp(Otp otp)
        {
            if (_usuarioRepositorio.Obter(otp.usuarioId) == null)
            {
                throw new Exception("Usuário não encontrado.");
            }
            return _otpRepositorio.CriarOtp(otp);
        }

        public Task<bool> UtilizacaoOtp(int codigoOtp)
        {
            _otpRepositorio.UtilizarOtp(codigoOtp);
            return _otpRepositorio.UtilizarOtp(codigoOtp);
        }

        public async Task<bool> ValidacaoOtp(int otp)
        {
            return await _otpRepositorio.ValidarOtp(otp);
        }
    }
}