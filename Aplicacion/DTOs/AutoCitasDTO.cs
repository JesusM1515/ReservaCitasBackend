using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs
{
    internal class AutoCitasDTO
    {
        public DateTime Fecha { get; set; }
        public string? TiempoDia { get; set; } //Matutino, vesperino, etc
        public string? EstadoCita { get; set; } //Cita disponible o no
        public TimeSpan Hora { get; set; }
        public TimeSpan HoraCierre { get; set; }
        public TimeSpan Duracion { get; set; }
        public TimeSpan DuracionTotal { get; set; }
        public int Minutos { get; set; }
        public int CitasDisponibles { get; set; }
        public int CitasTotal { get; set; }
    }
}
