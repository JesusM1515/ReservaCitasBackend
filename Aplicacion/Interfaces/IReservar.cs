using Aplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces
{
    public interface IReservar
    {
        IEnumerable<CitasDTO> GetCitas(); //Traer todas las citas
        void CitaReservada(int idCita, int idUser);
    }
}
