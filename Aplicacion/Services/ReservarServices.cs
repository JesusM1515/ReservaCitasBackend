using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using ReservaCitasBackend.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Services
{
    public class ReservarServices : IReservar
    {
        //Objeto del repositorio citas
       private readonly IRepoCitas irepocitas;

        //Objeto del repositorio usuarios
        private readonly IRepoAcc irepoacc;

        //Objeto para enviar el correo
        private readonly IEmail iemail;

        //Objeto log
        private readonly ILog logger;

        //Constructor
        public ReservarServices(IRepoCitas irepocitas, IRepoAcc irepoacc, IEmail iemail, ILog logger)
        {
            this.irepocitas = irepocitas;
            this.irepoacc = irepoacc;
            this.iemail = iemail;
            this.logger = logger;
        }

        //Mostrar las citas al usuario
        IEnumerable<CitasDTO> IReservar.GetCitas()
        {
            return irepocitas.GetDatos().Select(TablaCitas => new CitasDTO
            {
                Fecha = TablaCitas.Fecha,
                TiempoDia = TablaCitas.TiempoDia,
                EstadoCita = TablaCitas.EstadoCita,
                Hora = TablaCitas.Hora,
                HoraCierre = TablaCitas.HoraCierre,
                Duracion = TablaCitas.Duracion,
                CitasDisponible = TablaCitas.CitasDisponible,
                CitasTotal = TablaCitas.CitasTotal
            }).ToList();
            
        }

        //Logica de reservar citas
        void IReservar.CitaReservada(int idCita, int idUser)
        {
            var buscar = irepocitas.VerificarCita(idCita);
            var buscarUsuario = irepoacc.VerificarId(idUser);
            
            if (buscar == null)
            {
                string log = $"Usuario {buscarUsuario.NombreUsuario} intento reservar una cita inexistente";
                logger.LogError(log);

                throw new Exception("Cita no existe");
            }

            //Probablemente agregar que si la cita que el usuario tenia previamente es borrada se le permita tomar una nueva cita

            if (buscarUsuario.CitaReservada == true)
            {
                string log = $"Usuario {buscarUsuario.NombreUsuario} intento reservar mas de una cita";
                logger.LogWarning(log);

                throw new Exception("No se puede tener mas de una cita por usuario");
            }
            if (buscarUsuario.CitaReservada == false && buscar.CitasDisponible > 0)
            {
                buscarUsuario.CitaReservada = true;
                irepoacc.Update(buscarUsuario);

                buscar.CitasDisponible -= 1;
                irepocitas.Update(buscar);

                string log = $"Usuario {buscarUsuario.NombreUsuario} reservo una cita";
                logger.LogInfo(log);

                //Enviar correo de confirmacion
                iemail.SendEmail(buscarUsuario.Correo, buscar.ID_Citas);
            }
            if (buscar.CitasDisponible == 0)
            {
                buscar.EstadoCita = "Llena";
                buscarUsuario.CitaReservada = false;

                irepocitas.Update(buscar);
                irepoacc.Update(buscarUsuario);

                string log = $"Usuario {buscarUsuario.NombreUsuario} intento reservar una cita llena";
                logger.LogWarning(log);

                throw new Exception("Cita seleccionada llena");
            }
        }
    }
}
