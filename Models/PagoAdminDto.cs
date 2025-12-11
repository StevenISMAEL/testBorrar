using Pagos.Web.Pages.Pagos;

namespace Pagos.Web.Models
{
    public class PagoAdminDto
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public decimal Monto { get; set; }
        public TipoPagoDto TipoPago { get; set; }
        public EstadoPagoDto EstadoPago { get; set; }
        public DateTime FechaPago { get; set; }
    }

}
