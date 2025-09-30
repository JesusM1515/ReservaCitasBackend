using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs
{
    public class CitasDTO
    {
        public DateTime Fecha { get; set; }
        public string? TiempoDia { get; set; } //Matutino, vesperino, etc
        public string? EstadoCita { get; set; }
        public TimeSpan Hora { get; set; }
        public TimeSpan HoraCierre { get; set; }
        public int Duracion { get; set; }
        public int CitasDisponible { get; set; }
        public int CitasTotal { get; set; }
        public bool AutoCitas { get; set; }
    }
}
