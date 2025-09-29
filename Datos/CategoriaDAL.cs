using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; 
using Entidades;

namespace Datos
{
    public class CategoriaDAL
    {
private readonly string connectionString =
    "Server=localhost,1433;Initial Catalog=DBFACTURAS;User ID=Alejo1234;Password=Alejo1234;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";


        public List<Categoria> ObtenerTodos()
        {
            var lista = new List<Categoria>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM TBLCATEGORIAS", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Categoria
                    {
                        IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                        Nombre = reader["Nombre"].ToString(),
                        Descripcion = reader["Descripcion"].ToString()
                    });
                }
            }
            return lista;
        }

        public void Insertar(Categoria c)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO TBLCATEGORIAS (Nombre, Descripcion) VALUES (@nombre, @desc)", conn);
                cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@desc", c.Descripcion);
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Categoria c)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE TBLCATEGORIAS SET Nombre=@nombre, Descripcion=@desc WHERE IdCategoria=@id", conn);
                cmd.Parameters.AddWithValue("@id", c.IdCategoria);
                cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@desc", c.Descripcion);
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idCategoria)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM TBLCATEGORIAS WHERE IdCategoria=@id", conn);
                cmd.Parameters.AddWithValue("@id", idCategoria);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
