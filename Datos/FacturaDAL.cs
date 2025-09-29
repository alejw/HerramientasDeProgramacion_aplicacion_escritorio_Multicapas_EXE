using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; 
using Entidades;

namespace Datos
{
    public class FacturaDAL
    {
private readonly string connectionString =
    "Server=localhost,1433;Initial Catalog=DBFACTURAS;User ID=Alejo1234;Password=Alejo1234;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";


        public List<Factura> ObtenerTodas()
        {
            var lista = new List<Factura>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM TBLFACTURA", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Factura
                    {
                        IdFactura = Convert.ToInt32(reader["IdFactura"]),
                        DtmFecha = Convert.ToDateTime(reader["DtmFecha"]),
                        IdCliente = Convert.ToInt32(reader["IdCliente"]),
                        IdEmpleado = Convert.ToInt32(reader["IdEmpleado"]),
                        NumDescuento = Convert.ToDecimal(reader["NumDescuento"]),
                        NumImpuesto = Convert.ToDecimal(reader["NumImpuesto"]),
                        NumValorTotal = Convert.ToDecimal(reader["NumValorTotal"]),
                        IdEstado = Convert.ToInt32(reader["IdEstado"]),
                        DtmFechaModifica = reader["DtmFechaModifica"] != DBNull.Value ? Convert.ToDateTime(reader["DtmFechaModifica"]) : null,
                        StrUsuarioModifica = reader["StrUsuarioModifica"].ToString()
                    });
                }
            }
            return lista;
        }

        public void Insertar(Factura f)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"INSERT INTO TBLFACTURA 
                    (DtmFecha, IdCliente, IdEmpleado, NumDescuento, NumImpuesto, NumValorTotal, IdEstado, DtmFechaModifica, StrUsuarioModifica) 
                    VALUES 
                    (@fecha, @idCliente, @idEmpleado, @descuento, @impuesto, @valorTotal, @estado, @fechaModifica, @usuarioModifica)", conn);
                
                cmd.Parameters.AddWithValue("@fecha", f.DtmFecha);
                cmd.Parameters.AddWithValue("@idCliente", f.IdCliente);
                cmd.Parameters.AddWithValue("@idEmpleado", f.IdEmpleado);
                cmd.Parameters.AddWithValue("@descuento", f.NumDescuento);
                cmd.Parameters.AddWithValue("@impuesto", f.NumImpuesto);
                cmd.Parameters.AddWithValue("@valorTotal", f.NumValorTotal);
                cmd.Parameters.AddWithValue("@estado", f.IdEstado);
                cmd.Parameters.AddWithValue("@fechaModifica", f.DtmFechaModifica ?? DateTime.Now);
                cmd.Parameters.AddWithValue("@usuarioModifica", f.StrUsuarioModifica ?? "Sistema");
                
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idFactura)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM TBLFACTURA WHERE IdFactura=@id", conn);
                cmd.Parameters.AddWithValue("@id", idFactura);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Factura> ObtenerPorRango(DateTime inicio, DateTime fin)
        {
            var lista = new List<Factura>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM TBLFACTURA WHERE DtmFecha BETWEEN @inicio AND @fin", conn);
                cmd.Parameters.AddWithValue("@inicio", inicio);
                cmd.Parameters.AddWithValue("@fin", fin);

                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Factura
                    {
                        IdFactura = Convert.ToInt32(reader["IdFactura"]),
                        DtmFecha = Convert.ToDateTime(reader["DtmFecha"]),
                        IdCliente = Convert.ToInt32(reader["IdCliente"]),
                        IdEmpleado = Convert.ToInt32(reader["IdEmpleado"]),
                        NumDescuento = Convert.ToDecimal(reader["NumDescuento"]),
                        NumImpuesto = Convert.ToDecimal(reader["NumImpuesto"]),
                        NumValorTotal = Convert.ToDecimal(reader["NumValorTotal"]),
                        IdEstado = Convert.ToInt32(reader["IdEstado"]),
                        DtmFechaModifica = reader["DtmFechaModifica"] != DBNull.Value ? Convert.ToDateTime(reader["DtmFechaModifica"]) : null,
                        StrUsuarioModifica = reader["StrUsuarioModifica"].ToString()
                    });
                }
            }
            return lista;
        }

        public List<KeyValuePair<int, string>> ObtenerEmpleados()
        {
            var lista = new List<KeyValuePair<int, string>>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("SELECT IdEmpleado, StrNombre FROM TBLEMPLEADO WHERE IdEstado = 1", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new KeyValuePair<int, string>(
                        Convert.ToInt32(reader["IdEmpleado"]),
                        reader["StrNombre"].ToString()
                    ));
                }
            }
            return lista;
        }

        public List<KeyValuePair<int, string>> ObtenerClientes()
        {
            var lista = new List<KeyValuePair<int, string>>();
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("SELECT IdCliente, StrNombre FROM TBLCLIENTE WHERE IdEstado = 1", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new KeyValuePair<int, string>(
                        Convert.ToInt32(reader["IdCliente"]),
                        reader["StrNombre"].ToString()
                    ));
                }
            }
            return lista;
        }
    }
}
