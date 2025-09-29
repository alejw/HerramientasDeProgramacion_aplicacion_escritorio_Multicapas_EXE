using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class CategoriaBLL
    {
        private readonly CategoriaDAL categoriaDAL = new CategoriaDAL();

        public List<Categoria> ObtenerCategorias()
        {
            return categoriaDAL.ObtenerTodos();
        }

        public void AgregarCategoria(Categoria cat)
        {
            if (string.IsNullOrWhiteSpace(cat.Nombre))
                throw new Exception("El nombre es obligatorio.");

            categoriaDAL.Insertar(cat);
        }

        public void EditarCategoria(Categoria cat)
        {
            if (cat.IdCategoria <= 0)
                throw new Exception("La categoría no es válida.");

            categoriaDAL.Actualizar(cat);
        }

        public void EliminarCategoria(int idCategoria)
        {
            if (idCategoria <= 0)
                throw new Exception("La categoría no es válida.");

            categoriaDAL.Eliminar(idCategoria);
        }
    }
}
