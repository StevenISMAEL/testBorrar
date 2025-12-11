namespace Pagos.Web.Models
{
    public class PedidoDto
    {
        public int IdPedido { get; set; }
        public string Estado { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaPedido { get; set; }
        public List<DetallePedidoDto> Detalles { get; set; }
    }
}
