using Aplicacion.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ReservaCitasBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservarController : ControllerBase
    {
        private readonly IReservar ireservar;

        public ReservarController(IReservar ireservar)
        {
            this.ireservar = ireservar;
        }

        [HttpGet]
        public IActionResult GetCitas()
        {
            var GetCitas = ireservar.GetCitas();

            if (!GetCitas.Any())
            {
                return NoContent();
            }
            else
            {
                return Ok(GetCitas);
            }
        }

        [HttpPut("{idCita}/{idUser}")]
        public IActionResult ReservarCita(int idCita, int idUser)
        {
            ireservar.CitaReservada(idCita, idUser);

            return Ok();
        }
    }
}
