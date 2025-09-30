using ReservaCitasBackend.Modelos;

namespace ReservaCitasBackend.Repositorios.Interfaces
{
    public interface IRepoCitas
    {
        IEnumerable<MCitas> GetDatos(); //Traer todos los datos (entidad)
        MCitas? GetCitas(int id); //Traer las citas segun el id
        MCitas? VerificarCita(int id);
        void Add(MCitas mcitas); //Añadir datos a la bd
        void Update(MCitas mcitas);
        bool Delete(int id);
    }
}
