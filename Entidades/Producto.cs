namespace Entidades
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int IdCategoria { get; set; }
        public string Detalle { get; set; }
        public string Foto { get; set; }
        public int Stock { get; set; }
        public DateTime FechaModifica { get; set; }
        public string UsuarioModifica { get; set; }
    }
}
