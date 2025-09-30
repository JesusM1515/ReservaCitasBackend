using Microsoft.EntityFrameworkCore;
using ReservaCitasBackend.Modelos;

namespace Infraestructura.Persistencia.BaseDatos
{
    public class BD : DbContext
    {
        public BD(DbContextOptions<BD> dbContext) : base(dbContext) //Base de datos
        {
        
        }

        //Tablas (primero la entidad y despues el nombre de la tabla en la base de datos)
        public DbSet<MUsers> Usuarios { get; set; }
        public DbSet<MCitas> Citas { get; set; }
    }
}
