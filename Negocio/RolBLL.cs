using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class RolBLL
    {
        private readonly RolDAL rolDAL = new RolDAL();

        public List<Rol> ObtenerRoles()
        {
            return rolDAL.ObtenerTodos();
        }

        public void AgregarRol(Rol rol)
        {
            if (string.IsNullOrWhiteSpace(rol.StrDescripcion))
                throw new Exception("La descripción es obligatoria.");

            rolDAL.Insertar(rol);
        }

        public void EditarRol(Rol rol)
        {
            if (rol.IdRolEmpleado <= 0)
                throw new Exception("El rol no es válido.");

            rolDAL.Actualizar(rol);
        }

        public void EliminarRol(int idRol)
        {
            if (idRol <= 0)
                throw new Exception("El rol no es válido.");

            rolDAL.Eliminar(idRol);
        }
    }
}
