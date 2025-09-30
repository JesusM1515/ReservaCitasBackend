using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using ReservaCitasBackend.Modelos;
using ReservaCitasBackend.Repositorios.Interfaces;

namespace ReservaCitasBackend.Servicios
{
    public class AdmCitasServices : IAdminServices
    {
        //Objeto del repositorio
        private readonly IRepoCitas irepocitas;

        //Log
        private readonly ILog logger;

        //Constructor
        public AdmCitasServices(IRepoCitas irepocitas, ILog logger)
        {
            this.irepocitas = irepocitas;
            this.logger = logger;
        }

        //Crear cita
        void IAdminServices.Insert(CitasDTO CitasDTO)
        {
            if (CitasDTO == null) //Revisar si la condicion se cumple cuando todo es null o solo una parte***
            {
                string log = "Al crear una cita los datos se detectaron como null";
                logger.LogError(log);

                throw new Exception("Los datos son null");
            }
            else
            {
                var Mcitas = new MCitas
                {
                    Fecha = CitasDTO.Fecha,
                    TiempoDia = CitasDTO.TiempoDia,
                    EstadoCita = "Disponible",
                    Hora = CitasDTO.Hora,
                    HoraCierre = CitasDTO.HoraCierre,
                    Duracion = CitasDTO.Duracion,
                    CitasDisponible = CitasDTO.CitasDisponible,
                    CitasTotal = CitasDTO.CitasDisponible,
                    AutoCita = CitasDTO.AutoCitas
                };

                irepocitas.Add(Mcitas);

                string log = $"Administrador ha creado una cita con id {Mcitas.ID_Citas}";
                logger.LogInfo(log);

                Console.WriteLine("Cita creada");
            } 
        }

        //Actualiar info cita
        CitasDTO IAdminServices.Update(int id, CitasDTO CitasDTO)
        {
            //If para verificar si la cita a editar existe
            var verificar = irepocitas.VerificarCita(id);

            if (verificar == null)
            {
                string log = "Los datos enviados para actualizar la cita son null";
                logger.LogError(log);

                throw new Exception("La cita a editar no existe");
            }
            if (CitasDTO.CitasDisponible >= CitasDTO.CitasTotal)
            {
                string log = "Al actualizar una cita las citas disponibles no pueden ser mayor/igual a la cantidad de citas total";
                logger.LogError(log);

                throw new Exception("Las citas disponibles no pueden ser mayor/igual a la cantidad de citas total");
            }

            //***CAMBIAR PARA QUE CUANDO SE EDITE UNA CITA RESERVADA ENVIE A LOS USUARIOS UN CORREO***
            /*if (CitasDTO.EstadoCita.Equals("Reservada")) 
            {
                throw new Exception("Las citas reservadas no se pueden editar");
            }*/

            else
            {
                verificar.Fecha = CitasDTO.Fecha;
                verificar.TiempoDia = CitasDTO.TiempoDia;
                verificar.EstadoCita = "Disponible";
                verificar.Hora = CitasDTO.Hora;
                verificar.HoraCierre = CitasDTO.HoraCierre;
                verificar.Duracion = CitasDTO.Duracion;
                verificar.CitasDisponible = CitasDTO.CitasDisponible;
                verificar.CitasTotal = CitasDTO.CitasDisponible;
                verificar.AutoCita = CitasDTO.AutoCitas;

                irepocitas.Update(verificar);

                string log = $"Administrador edito la cita con el id {verificar.ID_Citas}";
                logger.LogInfo(log);

                Console.WriteLine("Cita actualizada");
            }

            return new CitasDTO 
            {
               Fecha = verificar.Fecha,
               TiempoDia = verificar.TiempoDia,
               EstadoCita = verificar.EstadoCita,
               Hora = verificar.Hora,
               HoraCierre = verificar.HoraCierre,
               Duracion = verificar.Duracion,
               CitasDisponible= verificar.CitasDisponible,
               CitasTotal = verificar.CitasTotal,
               AutoCitas = verificar.AutoCita
            };
        }

        //Traer citas por id
        CitasDTO IAdminServices.GetCitas(int id)
        {
            var obtenerCita = irepocitas.GetCitas(id);

            return new CitasDTO
            {
                Fecha = obtenerCita.Fecha,
                TiempoDia = obtenerCita.TiempoDia,
                EstadoCita = obtenerCita.EstadoCita,
                Hora = obtenerCita.Hora,
                HoraCierre = obtenerCita.HoraCierre,
                Duracion = obtenerCita.Duracion,
                CitasDisponible = obtenerCita.CitasDisponible,
                CitasTotal = obtenerCita.CitasTotal,
                AutoCitas = obtenerCita.AutoCita
            };

        }

        //Traer/mostrar todas las citas
        IEnumerable<CitasDTO> IAdminServices.GetDatos()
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
                CitasTotal = TablaCitas.CitasTotal,
                AutoCitas = TablaCitas.AutoCita
            }).ToList();
        }

        //Borrar cita
        bool IAdminServices.Delete(int id)
        {
            var deleteId = irepocitas.Delete(id);

            if (deleteId == false)
            {
                string log = $"Cita id {id} a eliminar no existe";
                logger.LogError(log);

                throw new Exception("Error al eliminar registro");
            }
            else
            {
                string log = $"Cita id {id} eliminada";
                logger.LogInfo(log);

                Console.WriteLine("Registro eliminado con exito");
                return true;
            }
        }
    }
}
