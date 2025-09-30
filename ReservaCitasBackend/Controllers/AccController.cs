using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ReservaCitasBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccController : ControllerBase
    {
        //Objeto de la interfaz para poder llamar al metodo que corresponde desde program
        private readonly IAccounts iaccount;

        //Constructor para inicializar el controllador, con la interfaz inyectada
        public AccController(IAccounts iaccount) 
        { 
         this.iaccount = iaccount;
        }

         //Añadir cuenta
         [HttpPost("Post-AddCuenta")]
         public IActionResult PostAdd(UsersDTO accountsDTO)
         {
            if (accountsDTO == null)
            {
                return BadRequest("Error al añadir");
            }
            else
            {
                iaccount.Add(accountsDTO);
                return Ok();
            }
         }

         //Login
         [HttpPost("Post-Login")]
         public IActionResult PostLogin(LoginDTO loginDTO)
         {
            if (loginDTO == null)
            {
                return BadRequest("Error al iniciar sesion");
            }
            try
            {
                var resultado = iaccount.Login(loginDTO);
                return Ok(resultado); // Esto contiene TipoUsuario
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        //GET
        [HttpGet("Get-Acc")]
        public IActionResult GetAcc()
        {
            var Getacc = iaccount.GetAcc();

            if (!Getacc.Any())
            {
                return NoContent();
            }
            else
            {
                return Ok(Getacc);
            }
        }

        //Actualizar cuenta
        [HttpPut("{id}")]
         public IActionResult PutAcc(int id, AdminDTO adminDTO)
         {
            var Update = iaccount.Update(id, adminDTO);

            if (Update == null)
            {
                return BadRequest("Error al actualizar");
            }
            else
            {
                return Ok();
            }
        }

         //Borrar cuenta
         [HttpDelete("{id}")]
         public IActionResult DeleteAcc(int id)
         {
            var delete = iaccount.Delete(id);

            if (!delete)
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
