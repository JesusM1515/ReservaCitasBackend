using Infraestructura.Persistencia.BaseDatos;
using Microsoft.EntityFrameworkCore;
using ReservaCitasBackend.Modelos;
using ReservaCitasBackend.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructura.Persistencia.Repositorios
{
    public class RepoCitas : IRepoCitas
    {
        //crear objeto de contexto (base de datos)
        private readonly BD BaseDatos;

        //Crear constructor con la base de datos como inyeccion
        public RepoCitas(BD BaseDatos)
        {
            this.BaseDatos = BaseDatos;
        }

        void IRepoCitas.Add(MCitas mcitas)
        {
            BaseDatos.Citas.Add(mcitas);
            BaseDatos.SaveChanges();
        }

        void IRepoCitas.Update(MCitas mcitas)
        {
            BaseDatos.Entry(mcitas).State = EntityState.Modified;
            BaseDatos.SaveChanges();
        }

        MCitas? IRepoCitas.GetCitas(int id)
        {
            return BaseDatos.Citas.FirstOrDefault(TablaCitas => TablaCitas.ID_Citas == id);
        }

        IEnumerable<MCitas> IRepoCitas.GetDatos()
        {
            return BaseDatos.Citas.ToList();
        }

        bool IRepoCitas.Delete(int id)
        {
            var buscar = BaseDatos.Citas.Find(id);

            if (buscar == null)
            {
                return false;
            }

            else 
            { 
                BaseDatos.Citas.Remove(buscar);
                BaseDatos.SaveChanges();
                return true;
            }
        }

        MCitas? IRepoCitas.VerificarCita(int id)
        {
            return BaseDatos.Citas.FirstOrDefault(TablaCitas => TablaCitas.ID_Citas == id);
        }
    }
}
