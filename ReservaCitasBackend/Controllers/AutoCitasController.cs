using Aplicacion.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ReservaCitasBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoCitasController : ControllerBase
    {
        private readonly ICitasAuto citasAuto;

        public AutoCitasController(ICitasAuto citasAuto)
        {
            this.citasAuto = citasAuto;
        }

        [HttpPut("{id}")]
        public IActionResult CitasAuto(int id)
        {
            try
            {
                citasAuto.IniciarAuto(id);
                return Ok();
            }
            catch (Exception ex) 
            { 
             return BadRequest(ex.Message);
            }
        }
    }
}
