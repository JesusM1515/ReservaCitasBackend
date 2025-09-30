using Aplicacion.DTOs;
using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces
{
    public interface IAccounts
    {
        void Add(UsersDTO accountsDTO); //Añadir datos a la bd
        LoginTipoUserDTO Login(LoginDTO loginDTO);
        AdminDTO Update(int id, AdminDTO adminDTO);
        bool Delete(int id);
        IEnumerable<AdminDTO> GetAcc();
    }
}