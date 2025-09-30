using Aplicacion.DTOs;
using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces
{
    public interface IAdminServices
    {
        IEnumerable<CitasDTO> GetDatos(); //Traer todos los datos
        CitasDTO GetCitas(int id); //Traer las citas segun el id
        void Insert(CitasDTO CitasDTO); //Insertar datos en la base de datos
        CitasDTO Update(int id, CitasDTO CitasDTO);
        bool Delete(int id);
    }
}
