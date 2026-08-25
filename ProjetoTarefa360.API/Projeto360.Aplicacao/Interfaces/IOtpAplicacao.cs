using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao.Interfaces
{
    public interface IOtpAplicacao
    {
        Task<bool> ValidacaoOtp(int otp);
        Task<int> CriacaoOtp(Otp otp);
        Task<bool> UtilizacaoOtp(int codigoOtp);
    }
}