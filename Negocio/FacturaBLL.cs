using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class FacturaBLL
    {
        private readonly FacturaDAL facturaDAL = new FacturaDAL();

        public List<Factura> ObtenerFacturas()
        {
            return facturaDAL.ObtenerTodas();
        }

        public void AgregarFactura(Factura fact)
        {
            // Validaciones de negocio
            if (fact.IdCliente <= 0)
                throw new Exception("El cliente es obligatorio.");
            if (fact.IdEmpleado <= 0)
                throw new Exception("El empleado es obligatorio.");
            if (fact.NumValorTotal <= 0)
                throw new Exception("El valor total debe ser mayor a 0.");

            facturaDAL.Insertar(fact);
        }

        public void EliminarFactura(int idFactura)
        {
            if (idFactura <= 0)
                throw new Exception("La factura no es válida.");

            facturaDAL.Eliminar(idFactura);
        }

        public List<Factura> ObtenerFacturasPorRango(DateTime inicio, DateTime fin)
        {
            if (inicio > fin)
                throw new Exception("La fecha de inicio no puede ser mayor que la final.");

            return facturaDAL.ObtenerPorRango(inicio, fin);
        }
    }
}
