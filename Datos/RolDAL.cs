using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; 
using Entidades;

namespace Datos
{
    public class RolDAL
    {
private readonly string connectionString =
    "Server=localhost,1433;Initial Catalog=DBFACTURAS;User ID=Alejo1234;Password=Alejo1234;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";


        public List<Rol> ObtenerTodos()
        {
            var lista = new List<Rol>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM TBLROLES", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Rol
                    {
                        IdRolEmpleado = Convert.ToInt32(reader["IdRolEmpleado"]),
                        StrDescripcion = reader["StrDescripcion"].ToString()
                    });
                }
            }
            return lista;
        }

        public void Insertar(Rol r)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO TBLROLES (StrDescripcion) VALUES (@desc)", conn);
                cmd.Parameters.AddWithValue("@desc", r.StrDescripcion);
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Rol r)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE TBLROLES SET StrDescripcion=@desc WHERE IdRolEmpleado=@id", conn);
                cmd.Parameters.AddWithValue("@id", r.IdRolEmpleado);
                cmd.Parameters.AddWithValue("@desc", r.StrDescripcion);
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idRol)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM TBLROLES WHERE IdRolEmpleado=@id", conn);
                cmd.Parameters.AddWithValue("@id", idRol);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
