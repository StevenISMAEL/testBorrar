namespace Pagos.Web.Models
{
    public class DetallePedidoDto
    {
        public int IdProducto { get; set; }
        public string NombreProductoSnapshot { get; set; }
        public decimal PrecioUnitarioSnapshot { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}
