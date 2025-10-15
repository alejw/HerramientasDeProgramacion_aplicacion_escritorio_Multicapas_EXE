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
            if (prod.PrecioVenta <= 0) // Cambiado de Precio a PrecioVenta
                throw new Exception("El precio de venta debe ser mayor a 0.");
            if (prod.PrecioCompra <= 0)
                throw new Exception("El precio de compra debe ser mayor a 0.");
            if (string.IsNullOrWhiteSpace(prod.Codigo))
                throw new Exception("El código es obligatorio.");

            productoDAL.Insertar(prod);
        }

        public void EditarProducto(Producto prod)
        {
            if (prod.IdProducto <= 0)
                throw new Exception("El producto no es válido.");
            if (string.IsNullOrWhiteSpace(prod.Nombre))
                throw new Exception("El nombre es obligatorio.");
            if (prod.PrecioVenta <= 0)
                throw new Exception("El precio de venta debe ser mayor a 0.");
            if (prod.PrecioCompra <= 0)
                throw new Exception("El precio de compra debe ser mayor a 0.");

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
