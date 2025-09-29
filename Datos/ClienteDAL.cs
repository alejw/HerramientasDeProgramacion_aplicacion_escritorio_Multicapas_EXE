using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; 
using Entidades;

namespace Datos
{
    public class ClienteDAL
    {
private readonly string connectionString =
    "Server=localhost,1433;Initial Catalog=DBFACTURAS;User ID=Alejo1234;Password=Alejo1234;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";


        public List<Cliente> ObtenerTodos()
        {
            var lista = new List<Cliente>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM TBLCLIENTES", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Cliente
                    {
                        IdCliente = Convert.ToInt32(reader["IdCliente"]),
                        StrNombre = reader["StrNombre"].ToString(),
                        NumDocumento = reader["NumDocumento"].ToString(),
                        StrDireccion = reader["StrDireccion"].ToString(),
                        StrTelefono = reader["StrTelefono"].ToString(),
                        StrEmail = reader["StrEmail"].ToString(),
                        DtmFechaModifica = Convert.ToDateTime(reader["DtmFechaModifica"]),
                        StrUsuarioModifica = reader["StrUsuarioModifica"].ToString()
                    });
                }
            }
            return lista;
        }

        public void Insertar(Cliente c)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO TBLCLIENTES 
                    (StrNombre, NumDocumento, StrDireccion, StrTelefono, StrEmail, DtmFechaModifica, StrUsuarioModifica)
                    VALUES (@nombre, @doc, @dir, @tel, @email, @fecha, @usuario)", conn);

                cmd.Parameters.AddWithValue("@nombre", c.StrNombre);
                cmd.Parameters.AddWithValue("@doc", c.NumDocumento);
                cmd.Parameters.AddWithValue("@dir", c.StrDireccion);
                cmd.Parameters.AddWithValue("@tel", c.StrTelefono);
                cmd.Parameters.AddWithValue("@email", c.StrEmail);
                cmd.Parameters.AddWithValue("@fecha", c.DtmFechaModifica);
                cmd.Parameters.AddWithValue("@usuario", c.StrUsuarioModifica);

                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Cliente c)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    UPDATE TBLCLIENTES SET 
                        StrNombre=@nombre, NumDocumento=@doc, StrDireccion=@dir, StrTelefono=@tel, StrEmail=@email, 
                        DtmFechaModifica=@fecha, StrUsuarioModifica=@usuario
                    WHERE IdCliente=@id", conn);

                cmd.Parameters.AddWithValue("@id", c.IdCliente);
                cmd.Parameters.AddWithValue("@nombre", c.StrNombre);
                cmd.Parameters.AddWithValue("@doc", c.NumDocumento);
                cmd.Parameters.AddWithValue("@dir", c.StrDireccion);
                cmd.Parameters.AddWithValue("@tel", c.StrTelefono);
                cmd.Parameters.AddWithValue("@email", c.StrEmail);
                cmd.Parameters.AddWithValue("@fecha", c.DtmFechaModifica);
                cmd.Parameters.AddWithValue("@usuario", c.StrUsuarioModifica);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idCliente)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM TBLCLIENTES WHERE IdCliente=@id", conn);
                cmd.Parameters.AddWithValue("@id", idCliente);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
