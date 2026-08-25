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
    public class OtpRepositorio : BaseRepositorio, IOtpRepositorio
    {
        public OtpRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }

        public async Task<int> CriarOtp(Otp otp)
        {
            _contexto.Otps.Add(otp);
            await _contexto.SaveChangesAsync();
            return otp.otp;
        }

        public async Task<bool> UtilizarOtp(int codigoOtp)
        {
            var otp = await _contexto.Otps.FirstOrDefaultAsync(o => o.otp == codigoOtp);
            if (otp == null) return false;
            otp.MarcarComoUtilizado();
            await _contexto.SaveChangesAsync();
            return true;
        }


        public async Task<bool> ValidarOtp(int otp)
        {
            return await _contexto.Otps.AnyAsync(o => o.otp == otp && !o.Utilizado && o.dataExpiracao > DateTime.UtcNow);
        }
    }
}