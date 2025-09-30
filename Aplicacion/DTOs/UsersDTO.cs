using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs
{
    public class UsersDTO
    {
        public string? NombreUsuario { get; set; }
        public string? Password { get; set; }
        public string? ConfirmarPassword { get; set; }
        public string? Correo { get; set; }
    }
}
