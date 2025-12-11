using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;
using Pagos.Web.Models;


namespace Pagos.Web.Pages.Pagos
{
    public class CrearModel : PageModel
    {
        private readonly HttpClient _pedidosClient;

        public CrearModel(IHttpClientFactory factory)
        {
            _pedidosClient = factory.CreateClient("ApiPedidos");
        }

        [BindProperty]
        public PagoCrearDto Pago { get; set; } = new();

        public List<SelectListItem> TiposPago { get; set; } = new();
        public List<SelectListItem> EstadosPago { get; set; } = new();
        public List<SelectListItem> Pedidos { get; set; } = new();

        public async Task OnGetAsync()
        {
            var tipos = await _pedidosClient.GetFromJsonAsync<List<TipoPagoDto>>("api/TiposPago") ?? new();

            TiposPago = tipos.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.Nombre
            }).ToList();

            var estados = await _pedidosClient.GetFromJsonAsync<List<EstadoPagoDto>>("api/EstadosPago") ?? new();

            EstadosPago = estados.Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.Estado
            }).ToList();
        }

        public async Task<IActionResult> OnGetPedidoAsync(int pedidoId)
        {
            var pedido = await _pedidosClient.GetFromJsonAsync<PedidoDto>($"api/Pedidos/{pedidoId}");

            Pago = new PagoCrearDto
            {
                PedidoId = pedido.IdPedido,
                Monto = pedido.Total,
                FechaPago = DateTime.Now
            };

            var tipos = await _pedidosClient.GetFromJsonAsync<List<TipoPagoDto>>("api/TiposPago") ?? new();
            TiposPago = tipos.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Nombre }).ToList();

            return Page();
        }



    }

    public class PagoCrearDto
    {
        public int PedidoId { get; set; }
        public decimal Monto { get; set; }
        public int TipoPagoId { get; set; }
        public int EstadoPagoId { get; set; }
        public DateTime FechaPago { get; set; } = DateTime.Today;

    }

    public class TipoPagoDto { public int Id { get; set; } public string Nombre { get; set; } = ""; }
    public class EstadoPagoDto { public int Id { get; set; } public string Estado { get; set; } = ""; }
   
}
