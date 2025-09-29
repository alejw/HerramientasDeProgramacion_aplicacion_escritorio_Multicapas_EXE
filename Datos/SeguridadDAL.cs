using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; 
using Entidades;

namespace Datos
{
    public class SeguridadDAL
    {
private readonly string connectionString =
    "Server=localhost,1433;Initial Catalog=DBFACTURAS;User ID=Alejo1234;Password=Alejo1234;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

        public List<Seguridad> ObtenerTodos()
        {
            var lista = new List<Seguridad>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand(@"
                    SELECT S.IdSeguridad, S.IdEmpleado, E.StrNombre, S.StrUsuario, S.StrClave, S.DtmFechaModifica, S.StrUsuarioModifico
                    FROM TBLSEGURIDAD S
                    JOIN TBLEMPLEADO E ON S.IdEmpleado = E.IdEmpleado", conn);

                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Seguridad
                    {
                        IdSeguridad = Convert.ToInt32(reader["IdSeguridad"]),
                        IdEmpleado = Convert.ToInt32(reader["IdEmpleado"]),
                        StrUsuario = reader["StrUsuario"].ToString(),
                        StrClave = reader["StrClave"].ToString(),
                        DtmFechaModifica = Convert.ToDateTime(reader["DtmFechaModifica"]),
                        StrUsuarioModifico = reader["StrUsuarioModifico"].ToString()
                    });
                }
            }
            return lista;
        }

        public void Insertar(Seguridad s)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO TBLSEGURIDAD (IdEmpleado, StrUsuario, StrClave, DtmFechaModifica, StrUsuarioModifico)
                    VALUES (@empleado, @usuario, @clave, @fecha, @modifico)", conn);

                cmd.Parameters.AddWithValue("@empleado", s.IdEmpleado);
                cmd.Parameters.AddWithValue("@usuario", s.StrUsuario);
                cmd.Parameters.AddWithValue("@clave", s.StrClave);
                cmd.Parameters.AddWithValue("@fecha", s.DtmFechaModifica);
                cmd.Parameters.AddWithValue("@modifico", s.StrUsuarioModifico);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idSeguridad)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM TBLSEGURIDAD WHERE IdSeguridad=@id", conn);
                cmd.Parameters.AddWithValue("@id", idSeguridad);
                cmd.ExecuteNonQuery();
            }
        }

        public bool ValidarUsuario(string usuario, string clave)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM TBLSEGURIDAD WHERE StrUsuario=@usuario AND StrClave=@clave", conn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@clave", clave);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public void ActualizarClave(Seguridad s)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    UPDATE TBLSEGURIDAD 
                    SET StrClave = @clave,
                        DtmFechaModifica = @fecha,
                        StrUsuarioModifico = @modifico
                    WHERE IdSeguridad = @id", conn);

                cmd.Parameters.AddWithValue("@id", s.IdSeguridad);
                cmd.Parameters.AddWithValue("@clave", s.StrClave);
                cmd.Parameters.AddWithValue("@fecha", s.DtmFechaModifica);
                cmd.Parameters.AddWithValue("@modifico", s.StrUsuarioModifico);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
