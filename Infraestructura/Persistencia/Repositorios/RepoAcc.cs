using Aplicacion.Interfaces;
using Infraestructura.Persistencia.BaseDatos;
using Microsoft.EntityFrameworkCore;
using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructura.Persistencia.Repositorios
{
    public class RepoAcc : IRepoAcc
    {
        //crear objeto de contexto (base de datos)
        private readonly BD BaseDatos;

        //Crear constructor con la base de datos como inyeccion
        public RepoAcc(BD BaseDatos)
        {
            this.BaseDatos = BaseDatos;
        }

        //Add
        void IRepoAcc.Add(MUsers usuarios)
        {  
            BaseDatos.Usuarios.Add(usuarios);
            BaseDatos.SaveChanges();
        }

        //Verificar correo
        bool IRepoAcc.VerificarCorreo(string correo)
        {
            return BaseDatos.Usuarios.Any(TablaUsers => TablaUsers.Correo == correo);
        }

        //Verificar usuario para el login
        MUsers? IRepoAcc.VerificarUsuario(string correo, string password)
        {
          return BaseDatos.Usuarios.FirstOrDefault(
                TablaUsers => TablaUsers.Correo == correo && TablaUsers.Pass == password);
        }

        //Update
        void IRepoAcc.Update(MUsers usuarios)
        {
            BaseDatos.Entry(usuarios).State = EntityState.Modified;
            BaseDatos.SaveChanges();
        }

        //Get
        IEnumerable<MUsers> IRepoAcc.GetAcc()
        {
            return BaseDatos.Usuarios.ToList();
        }

        //Verificar ID de usuario
        MUsers? IRepoAcc.VerificarId(int id)
        {
            return BaseDatos.Usuarios.FirstOrDefault(TablaUsers => TablaUsers.ID_User == id);
        }

        //Delete
        bool IRepoAcc.Delete(int id)
        {
            var buscar = BaseDatos.Usuarios.Find(id);

            //No es una validacion de logica, SI NO, una verificacion para evitar posibles errores
            if (buscar == null)
            {
                return false;
            }
            else
            {
                BaseDatos.Remove(buscar);
                BaseDatos.SaveChanges();
                return true;
            }
        }
    }
}
