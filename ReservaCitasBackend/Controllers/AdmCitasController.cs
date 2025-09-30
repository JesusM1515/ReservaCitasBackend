using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ReservaCitasBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdmCitasController : ControllerBase
    {
        //Objeto de la interfaz para poder llamar al metodo que corresponde desde program
        private readonly IAdminServices iadminServices;

        //Constructor para inicializar el controllador, con la interfaz inyectada
        public AdmCitasController(IAdminServices iadminServices)
        {
            this.iadminServices = iadminServices;
        }

        //Añadir/crear cita
        [HttpPost]
         public IActionResult Postadd(CitasDTO citasDTO)
         {
            if (citasDTO == null)
            {
                return BadRequest();
            }
            else
            {
                iadminServices.Insert(citasDTO);
                return Ok();
            }
         }

         //Actualizar cita
         [HttpPut("{id}")]
         public IActionResult PutUpdate(int id, CitasDTO citasDTO)
         {
            var update = iadminServices.Update(id, citasDTO);

            if (update == null) 
            {
                return BadRequest();
            }
            else
            {
                return Ok();
            }
         }

         //Traer todas las citas
         [HttpGet]
         public IActionResult GetAll()
         {
            var GetAll = iadminServices.GetDatos();

            if (!GetAll.Any())
            {
                return NoContent();
            }
            else
            {
                return Ok(GetAll);
            }
         }

         //Traer citas especificas
         [HttpGet ("{id}")]
         public IActionResult GetById(int id)
         {
            var GetById = iadminServices.GetCitas(id);

            if (GetById == null)
            {
                return NoContent();
            }
            else
            {
                return Ok(GetById);
            }
         }

         //Delete
         [HttpDelete ("{id}")]
         public IActionResult Delete(int id)
         {
            var delete = iadminServices.Delete(id);

            if(!delete)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }
         } 
    }
}
