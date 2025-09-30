using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReservaCitasBackend.Modelos;
using ReservaCitasBackend.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Services
{
    public class AutoCitasServices : ICitasAuto
    {
        private readonly IServiceProvider serviceProvider;
        private readonly ILog logger;

        private Timer timer;

        public AutoCitasServices(IServiceProvider serviceProvider, ILog logger) 
        { 
         this.serviceProvider = serviceProvider;
            this.logger = logger;
        }

        //Flujo automatico
        void ICitasAuto.IniciarAuto(int id)
        {
            timer = new Timer(objecto => {
                int id = (int)objecto;

                using (var scope = serviceProvider.CreateScope())
                {
                    var irepocitas = scope.ServiceProvider.GetRequiredService<IRepoCitas>();
                    ((ICitasAuto)this).Insert(id, irepocitas);
                }
                    
            },id, TimeSpan.Zero, TimeSpan.FromSeconds(5));
        }

        void ICitasAuto.Insert(object estado, IRepoCitas irepocitas)
        {
            int id = (int)estado;

            var cita = irepocitas.VerificarCita(id);

            if (cita == null)
            {
                timer.Dispose();

                string log = "No existe la cita y por lo tanto se cancela su creacion automatica";
                logger.LogError(log);

                throw new Exception("No existe la cita y por lo tanto se cancela su creacion automatica");
            }

            if (cita.AutoCita == true && cita.CitasDisponible > 0)
            {
                var Mcitas = new MCitas
                {
                    Fecha = cita.Fecha,
                    TiempoDia = cita.TiempoDia,
                    EstadoCita = cita.EstadoCita,
                    Hora = cita.Hora,
                    HoraCierre = cita.HoraCierre,
                    Duracion = cita.Duracion,
                    CitasDisponible = cita.CitasDisponible -= 1,
                    CitasTotal = cita.CitasTotal,
                    AutoCita = cita.AutoCita
                };
                irepocitas.Add(Mcitas);

                string log = "Cita automatica creada";
                logger.LogInfo(log);

                Console.WriteLine("Cita automatica creada");
            }

            if (cita.CitasDisponible == 0)
            {
                cita.EstadoCita = "Llena";

                irepocitas.Update(cita);

                string log = "Cita llena, se cancela la creacion automatica";
                logger.LogInfo(log);

                timer.Dispose();
            }
        }
    }
}
