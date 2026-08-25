using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Interfaces
{
    public interface IOtpRepositorio
    {
        Task<bool> ValidarOtp(int otp);
        Task<int> CriarOtp(Otp otp);
        Task<bool> UtilizarOtp(int codigoOtp);
    }
}