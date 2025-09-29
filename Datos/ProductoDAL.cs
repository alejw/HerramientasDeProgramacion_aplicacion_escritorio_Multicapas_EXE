using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; 
using Entidades;

namespace Datos
{
    public class ProductoDAL
    {
private readonly string connectionString =
    "Server=localhost,1433;Initial Catalog=DBFACTURAS;User ID=Alejo1234;Password=Alejo1234;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

        public List<Producto> ObtenerTodos()
        {
            var lista = new List<Producto>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM TBLPRODUCTO", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        Nombre = reader["StrNombre"].ToString(),
                        Codigo = reader["StrCodigo"].ToString(),
                        Precio = Convert.ToDecimal(reader["NumPrecioVenta"])
                    });
                }
            }
            return lista;
        }

        public void Insertar(Producto p)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO TBLPRODUCTO (StrNombre, StrCodigo, NumPrecioVenta) VALUES (@nombre, @codigo, @precio)", conn);
                cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@precio", p.Precio);
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Producto p)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE TBLPRODUCTO SET StrNombre=@nombre, StrCodigo=@codigo, NumPrecioVenta=@precio WHERE IdProducto=@id", conn);
                cmd.Parameters.AddWithValue("@id", p.IdProducto);
                cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@precio", p.Precio);
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idProducto)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM TBLPRODUCTO WHERE IdProducto=@id", conn);
                cmd.Parameters.AddWithValue("@id", idProducto);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
