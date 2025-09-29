namespace Entidades
{
    public class Factura
    {
        public int IdFactura { get; set; }
        public DateTime DtmFecha { get; set; }
        public int IdCliente { get; set; }
        public int IdEmpleado { get; set; }
        public decimal NumDescuento { get; set; }
        public decimal NumImpuesto { get; set; }
        public decimal NumValorTotal { get; set; }
        public int IdEstado { get; set; }
        public DateTime? DtmFechaModifica { get; set; }
        public string StrUsuarioModifica { get; set; }
    }
}
