using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; 
using Entidades;

namespace Datos
{
    public class EmpleadoDAL
    {
private readonly string connectionString =
    "Server=localhost,1433;Initial Catalog=DBFACTURAS;User ID=Alejo1234;Password=Alejo1234;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";


        public List<Empleado> ObtenerTodos()
        {
            var lista = new List<Empleado>();
            using (var conn = new SqlConnection(connectionString))
            {
                try
                {
                    var cmd = new SqlCommand("SELECT * FROM TBLEMPLEADO", conn);
                    conn.Open();
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Empleado
                        {
                            IdEmpleado = Convert.ToInt32(reader["IdEmpleado"]),
                            StrNombre = reader["StrNombre"].ToString(),
                            NumDocumento = reader["NumDocumento"].ToString(),
                            StrDireccion = reader["StrDireccion"].ToString(),
                            StrTelefono = reader["StrTelefono"].ToString(),
                            StrEmail = reader["StrEmail"].ToString(),
                            IdRolEmpleado = Convert.ToInt32(reader["IdRolEmpleado"]),
                            DtmIngreso = Convert.ToDateTime(reader["DtmIngreso"]),
                            DtmRetiro = reader["DtmRetiro"] != DBNull.Value ? Convert.ToDateTime(reader["DtmRetiro"]) : DateTime.Now,
                            StrDatosAdicionales = reader["StrDatosAdicionales"]?.ToString() ?? "",
                            DtmFechaModifica = Convert.ToDateTime(reader["DtmFechaModifica"]),
                            StrUsuarioModifico = reader["StrUsuarioModifico"].ToString()
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al obtener empleados: {ex.Message}");
                }
            }
            return lista;
        }

        public void Insertar(Empleado e)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO TBLEMPLEADO 
                    (StrNombre, NumDocumento, StrDireccion, StrTelefono, StrEmail, IdRolEmpleado, DtmIngreso, DtmRetiro, StrDatosAdicionales, DtmFechaModifica, StrUsuarioModifico)
                    VALUES (@nombre, @doc, @dir, @tel, @email, @rol, @ingreso, @retiro, @datos, @fecha, @usuario)", conn);

                cmd.Parameters.AddWithValue("@nombre", e.StrNombre);
                cmd.Parameters.AddWithValue("@doc", e.NumDocumento);
                cmd.Parameters.AddWithValue("@dir", e.StrDireccion);
                cmd.Parameters.AddWithValue("@tel", e.StrTelefono);
                cmd.Parameters.AddWithValue("@email", e.StrEmail);
                cmd.Parameters.AddWithValue("@rol", e.IdRolEmpleado);
                cmd.Parameters.AddWithValue("@ingreso", e.DtmIngreso);
                cmd.Parameters.AddWithValue("@retiro", e.DtmRetiro);
                cmd.Parameters.AddWithValue("@datos", e.StrDatosAdicionales);
                cmd.Parameters.AddWithValue("@fecha", e.DtmFechaModifica);
                cmd.Parameters.AddWithValue("@usuario", e.StrUsuarioModifico);

                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Empleado e)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    UPDATE TBLEMPLEADO SET 
                        StrNombre=@nombre, NumDocumento=@doc, StrDireccion=@dir, StrTelefono=@tel, StrEmail=@email, 
                        IdRolEmpleado=@rol, DtmIngreso=@ingreso, DtmRetiro=@retiro, StrDatosAdicionales=@datos, 
                        DtmFechaModifica=@fecha, StrUsuarioModifico=@usuario
                    WHERE IdEmpleado=@id", conn);

                cmd.Parameters.AddWithValue("@id", e.IdEmpleado);
                cmd.Parameters.AddWithValue("@nombre", e.StrNombre);
                cmd.Parameters.AddWithValue("@doc", e.NumDocumento);
                cmd.Parameters.AddWithValue("@dir", e.StrDireccion);
                cmd.Parameters.AddWithValue("@tel", e.StrTelefono);
                cmd.Parameters.AddWithValue("@email", e.StrEmail);
                cmd.Parameters.AddWithValue("@rol", e.IdRolEmpleado);
                cmd.Parameters.AddWithValue("@ingreso", e.DtmIngreso);
                cmd.Parameters.AddWithValue("@retiro", e.DtmRetiro);
                cmd.Parameters.AddWithValue("@datos", e.StrDatosAdicionales);
                cmd.Parameters.AddWithValue("@fecha", e.DtmFechaModifica);
                cmd.Parameters.AddWithValue("@usuario", e.StrUsuarioModifico);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idEmpleado)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM TBLEMPLEADO WHERE IdEmpleado=@id", conn);
                cmd.Parameters.AddWithValue("@id", idEmpleado);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
