using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class ProductoBLL
    {
        private readonly ProductoDAL productoDAL = new ProductoDAL();

        public List<Producto> ObtenerProductos()
        {
            return productoDAL.ObtenerTodos();
        }

        public void AgregarProducto(Producto prod)
        {
            if (string.IsNullOrWhiteSpace(prod.Nombre))
                throw new Exception("El nombre es obligatorio.");
            if (prod.Precio <= 0)
                throw new Exception("El precio debe ser mayor a 0.");

            productoDAL.Insertar(prod);
        }

        public void EditarProducto(Producto prod)
        {
            if (prod.IdProducto <= 0)
                throw new Exception("El producto no es válido.");

            productoDAL.Actualizar(prod);
        }

        public void EliminarProducto(int idProducto)
        {
            if (idProducto <= 0)
                throw new Exception("El producto no es válido.");

            productoDAL.Eliminar(idProducto);
        }
    }
}
