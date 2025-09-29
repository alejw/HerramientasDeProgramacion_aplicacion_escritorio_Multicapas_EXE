using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class SeguridadBLL
    {
        private readonly SeguridadDAL seguridadDAL = new SeguridadDAL();

        public List<Seguridad> ObtenerAsignaciones()
        {
            return seguridadDAL.ObtenerTodos();
        }

        public void AsignarUsuario(Seguridad seg)
        {
            if (seg.IdEmpleado <= 0)
                throw new Exception("Debe seleccionar un empleado.");
            if (string.IsNullOrWhiteSpace(seg.StrUsuario))
                throw new Exception("El usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(seg.StrClave))
                throw new Exception("La clave es obligatoria.");

            seg.DtmFechaModifica = DateTime.Now;
            seguridadDAL.Insertar(seg);
        }

        public void EliminarAsignacion(int idSeguridad)
        {
            if (idSeguridad <= 0)
                throw new Exception("La asignación no es válida.");

            seguridadDAL.Eliminar(idSeguridad);
        }

        public bool ValidarUsuario(string usuario, string clave)
        {
            return seguridadDAL.ValidarUsuario(usuario, clave);
        }

        public void ActualizarClave(Seguridad seg)
        {
            if (seg.IdSeguridad <= 0)
                throw new Exception("El usuario no es válido.");
            if (string.IsNullOrWhiteSpace(seg.StrClave))
                throw new Exception("La clave es obligatoria.");

            seguridadDAL.ActualizarClave(seg);
        }
    }
}
