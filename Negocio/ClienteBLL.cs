using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class ClienteBLL
    {
        private readonly ClienteDAL clienteDAL = new ClienteDAL();

        public List<Cliente> ObtenerClientes()
        {
            return clienteDAL.ObtenerTodos();
        }

        public void AgregarCliente(Cliente cli)
        {
            if (string.IsNullOrWhiteSpace(cli.StrNombre))
                throw new Exception("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(cli.NumDocumento))
                throw new Exception("El documento es obligatorio.");

            cli.DtmFechaModifica = DateTime.Now;
            clienteDAL.Insertar(cli);
        }

        public void EditarCliente(Cliente cli)
        {
            if (cli.IdCliente <= 0)
                throw new Exception("El cliente no es válido.");

            cli.DtmFechaModifica = DateTime.Now;
            clienteDAL.Actualizar(cli);
        }

        public void EliminarCliente(int idCliente)
        {
            if (idCliente <= 0)
                throw new Exception("El cliente no es válido.");

            clienteDAL.Eliminar(idCliente);
        }
    }
}
