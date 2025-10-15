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
                var cmd = new SqlCommand(@"
                    SELECT IdProducto, StrNombre, StrCodigo, NumPrecioCompra, 
                           NumPrecioVenta, IdCategoria, StrDetalle, strFoto, 
                           NumStock, DtmFechaModifica, StrUsuarioModifica 
                    FROM TBLPRODUCTO", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        Nombre = reader["StrNombre"].ToString(),
                        Codigo = reader["StrCodigo"].ToString(),
                        PrecioCompra = Convert.ToDecimal(reader["NumPrecioCompra"]),
                        PrecioVenta = Convert.ToDecimal(reader["NumPrecioVenta"]),
                        IdCategoria = reader["IdCategoria"] != DBNull.Value ? 
                            Convert.ToInt32(reader["IdCategoria"]) : 0,
                        Detalle = reader["StrDetalle"]?.ToString(),
                        Foto = reader["strFoto"]?.ToString(),
                        Stock = Convert.ToInt32(reader["NumStock"]),
                        FechaModifica = Convert.ToDateTime(reader["DtmFechaModifica"]),
                        UsuarioModifica = reader["StrUsuarioModifica"].ToString()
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
                var cmd = new SqlCommand(@"
                    INSERT INTO TBLPRODUCTO 
                    (StrNombre, StrCodigo, NumPrecioCompra, NumPrecioVenta, 
                     IdCategoria, StrDetalle, strFoto, NumStock, 
                     DtmFechaModifica, StrUsuarioModifica) 
                    VALUES 
                    (@nombre, @codigo, @precioCompra, @precioVenta, 
                     @idCategoria, @detalle, @foto, @stock, 
                     @fecha, @usuario)", conn);
                
                cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@precioCompra", p.PrecioCompra);
                cmd.Parameters.AddWithValue("@precioVenta", p.PrecioVenta);
                cmd.Parameters.AddWithValue("@idCategoria", (object)p.IdCategoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@detalle", (object)p.Detalle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@foto", (object)p.Foto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@stock", p.Stock);
                cmd.Parameters.AddWithValue("@fecha", p.FechaModifica);
                cmd.Parameters.AddWithValue("@usuario", p.UsuarioModifica);
                
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Producto p)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    UPDATE TBLPRODUCTO 
                    SET StrNombre = @nombre, 
                        StrCodigo = @codigo, 
                        NumPrecioCompra = @precioCompra,
                        NumPrecioVenta = @precioVenta,
                        IdCategoria = @idCategoria,
                        StrDetalle = @detalle,
                        strFoto = @foto,
                        NumStock = @stock,
                        DtmFechaModifica = @fecha,
                        StrUsuarioModifica = @usuario
                    WHERE IdProducto = @id", conn);
                
                cmd.Parameters.AddWithValue("@id", p.IdProducto);
                cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@precioCompra", p.PrecioCompra);
                cmd.Parameters.AddWithValue("@precioVenta", p.PrecioVenta);
                cmd.Parameters.AddWithValue("@idCategoria", (object)p.IdCategoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@detalle", (object)p.Detalle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@foto", (object)p.Foto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@stock", p.Stock);
                cmd.Parameters.AddWithValue("@fecha", p.FechaModifica);
                cmd.Parameters.AddWithValue("@usuario", p.UsuarioModifica);
                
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
