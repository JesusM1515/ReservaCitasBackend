using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Services
{
    public class AccountsServices : IAccounts
    {
        //Repositorio para la base de datos
        private readonly IRepoAcc irepoAcc;

        //log
        private readonly ILog logger;

        //Constructor para inyectar repositorio
        public AccountsServices(IRepoAcc irepoAcc, ILog logger)
        {
            this.irepoAcc = irepoAcc;
            this.logger = logger;
        }

        //Add
        void IAccounts.Add(UsersDTO usersDTO)
        {
            //If para validar si el usuario ya esta registrado
            var verificar = irepoAcc.VerificarCorreo(usersDTO.Correo);

            if (verificar)
            {
                string log = "Correo ingresado se encuentra registrado";
                logger.LogWarning(log);

                Console.WriteLine("El correo ingresado ya se encuentra en uso");
            }
            else
            {
                //Verificar que las contraseñas coincidan
                if (usersDTO.Password != usersDTO.ConfirmarPassword)
                {
                    string log = "Contraseñas no coinciden";
                    logger.LogWarning(log);

                    throw new Exception("Contraseñas no coinciden");
                }
                    //Mapeo para (por a asi decirlo) traducir la entidad usuarios al dto
                    var Musers = new MUsers
                    {
                    NombreUsuario = usersDTO.NombreUsuario,
                    Pass = usersDTO.Password,
                    Correo = usersDTO.Correo,
                    TipoUsuario = "Usuario",
                    CitaReservada = false
                    };

                irepoAcc.Add(Musers);

                string log1 = "Usuario registrado";
                logger.LogInfo(log1);

                Console.WriteLine("Usuario registrado");
            }    
        }

        //Login
        LoginTipoUserDTO IAccounts.Login(LoginDTO loginDTO)
        {
            var usuarios = irepoAcc.VerificarUsuario(loginDTO.Correo, loginDTO.Password);

            if (usuarios == null)
            {
                string log = "El usuario con el que intento iniciar sesion no existe";
                logger.LogError(log);

                throw new Exception("El usuario ingresado no existe");
            }

            //Variable para devolver el tipo de usuario
            string tipoUsuario = usuarios.TipoUsuario;

            if(!string.Equals(tipoUsuario, "Usuario") && !string.Equals(tipoUsuario, "Admin"))
            {
                string log = "Tipo de usuario no permitido";
                logger.LogWarning(log);

                throw new Exception("Tipo de usuario no permitido");
            }
            
            logger.LogInfo($"Sesion iniciada como {tipoUsuario}");

            return new LoginTipoUserDTO { TipoUsuario = tipoUsuario};
        }

        //Delete
        bool IAccounts.Delete(int id)
        {
            var borrar = irepoAcc.Delete(id);

            if (borrar == false)
            {
                string log = "Error al eliminar registro";
                logger.LogError(log);

                throw new Exception("Error al eliminar registro");
            }

            else
            {
                string log = $"Cita con id {id} ha sido eliminada";
                logger.LogInfo(log);

                Console.WriteLine("Registro eliminado con exito");
                return true;
            }
        }

        //GET
        IEnumerable<AdminDTO> IAccounts.GetAcc()
        {
            return irepoAcc.GetAcc().Select(TablaUsers => new AdminDTO
            {
                NombreUsuario = TablaUsers.NombreUsuario,
                Password = TablaUsers.Pass,
                Correo = TablaUsers.Correo,
                TipoUsuario = TablaUsers.TipoUsuario,
                CitaReservada = TablaUsers.CitaReservada
            }).ToList();
        }

        //Update, solo para el admin
        AdminDTO IAccounts.Update(int id, AdminDTO adminDTO)
        {
            //If para verificar si el usuario a editar existe
            var usuarios = irepoAcc.VerificarId(id);

            if (usuarios == null)
            {
                string log = $"Usuario ingresado para actualizar no existe";
                logger.LogError(log);

                throw new Exception("El usuario ingresado no existe");
            }

            else
            {
                //Confirmar que las contraseñas coincidan
                if (adminDTO.Password != adminDTO.ConfirmarPassword)
                {
                    string log = "Contraseña para actualizar no coinciden";
                    logger.LogError(log);

                    throw new Exception("Contraseñas no coinciden");
                }

                //Mapeo para (por a asi decirlo) traducir la entidad usuarios al dto
                    usuarios.NombreUsuario = adminDTO.NombreUsuario;
                    usuarios.Pass = adminDTO.Password;
                    usuarios.Correo = adminDTO.Correo;
                    usuarios.TipoUsuario = adminDTO.TipoUsuario;
                    usuarios.CitaReservada = adminDTO.CitaReservada;
                

                irepoAcc.Update(usuarios);

                string log1 = $"Informacion de usuario {usuarios.NombreUsuario} actualizada";
                logger.LogInfo(log1);

                Console.WriteLine("Usuario Actualizado");

                //Convertir entidad a DTO de salida
                return new AdminDTO
                {
                    NombreUsuario = usuarios.NombreUsuario,
                    Password = usuarios.Pass,
                    Correo = usuarios.Correo,
                    TipoUsuario = usuarios.TipoUsuario,
                    CitaReservada = usuarios.CitaReservada
                };
            }  
        }
    }
}
