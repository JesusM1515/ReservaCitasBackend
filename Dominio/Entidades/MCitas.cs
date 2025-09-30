using System.ComponentModel.DataAnnotations;

namespace ReservaCitasBackend.Modelos
{
    public class MCitas
    {
        [Key]
        public int ID_Citas {  get; set; }
        public DateTime Fecha { get; set; }
        public string? TiempoDia { get; set; } //Matutino, vesperino, etc
        public string? EstadoCita { get; set; } //Cita disponible o no
        public TimeSpan Hora {  get; set; }
        public TimeSpan HoraCierre { get; set; }
        public int Duracion { get; set; }
        public int CitasDisponible { get; set; }
        public int CitasTotal { get; set; }
        public bool AutoCita { get; set; }
    }
}
