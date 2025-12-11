namespace Pagos.Web.Models
{
    public class CrearPedidoDto
    {
        public List<ProductoItemDto> Productos { get; set; } = new();
    }

    public class ProductoItemDto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }

}
