using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class EmpleadoBLL
    {
        private readonly EmpleadoDAL empleadoDAL = new EmpleadoDAL();

        public List<Empleado> ObtenerEmpleados()
        {
            return empleadoDAL.ObtenerTodos();
        }

        public void AgregarEmpleado(Empleado emp)
        {
            if (string.IsNullOrWhiteSpace(emp.StrNombre))
                throw new Exception("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(emp.NumDocumento))
                throw new Exception("El documento es obligatorio.");

            emp.DtmFechaModifica = DateTime.Now;
            empleadoDAL.Insertar(emp);
        }

        public void EditarEmpleado(Empleado emp)
        {
            if (emp.IdEmpleado <= 0)
                throw new Exception("El empleado no es válido.");

            emp.DtmFechaModifica = DateTime.Now;
            empleadoDAL.Actualizar(emp);
        }

        public void EliminarEmpleado(int idEmpleado)
        {
            if (idEmpleado <= 0)
                throw new Exception("El empleado no es válido.");

            empleadoDAL.Eliminar(idEmpleado);
        }
    }
}
