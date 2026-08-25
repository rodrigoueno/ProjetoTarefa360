using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto360.Dominio.Entidades
{
    public class Otp
    {
        public int Id { get; set; }
        public int usuarioId { get; set; }
        public int otp { get; set; }
        public DateTime dataExpiracao { get; set; }
        public bool Utilizado { get; set; }
        public Usuario Usuario { get; set; }

        public Otp(int usuarioId, int otp)
        {
            this.usuarioId = usuarioId;
            this.otp = otp;
            Utilizado = false;
            dataExpiracao = DateTime.UtcNow.AddMinutes(15);
        }

        public void MarcarComoUtilizado()
        {
            Utilizado = true;
        }
    }
}