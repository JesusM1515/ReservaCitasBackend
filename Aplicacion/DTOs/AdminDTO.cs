using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs
{
    public class AdminDTO
    {
        public string? NombreUsuario { get; set; }
        public string? Password { get; set; }
        public string? ConfirmarPassword { get; set; }
        public string? Correo { get; set; }
        public string? TipoUsuario { get; set; }
        public bool CitaReservada { get; set; }
    }
}
