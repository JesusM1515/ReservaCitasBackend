using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces
{
    public interface IRepoAcc
    {
        void Add(MUsers usuarios); //Añadir datos a la bd
        void Update(MUsers usuarios); //Actualizar info del usuarios (solo el admin puede)
        bool Delete(int id); //Borrar info usuarios (solo el admin puede)
        IEnumerable<MUsers> GetAcc();
        bool VerificarCorreo(string correo);
        public MUsers? VerificarUsuario(string correo, string password);
        public MUsers? VerificarId(int id);
    }
}
