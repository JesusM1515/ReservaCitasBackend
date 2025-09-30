using ReservaCitasBackend.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces
{
    public interface ICitasAuto
    {
        void Insert(object objeto, IRepoCitas irepocitas); //Crear las citas automaticas
        void IniciarAuto(int id);//Inicializar la automatizacion
    }
}
