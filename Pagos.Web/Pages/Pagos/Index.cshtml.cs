using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using Pagos.Web.Models;

namespace Pagos.Web.Pages.Pagos
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiPedidos");
        }

        public List<PagoListDto> Pagos { get; set; } = new();


        public async Task OnGetAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<PagoListDto>>("api/Pagos");
            if (result != null)
                Pagos = result;
        }
    }

    public class PagoListDto
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public decimal Monto { get; set; }
        public TipoPagoDto? TipoPago { get; set; }
        public EstadoPagoDto? EstadoPago { get; set; }

        public DateTime FechaPago { get; set; }
    }
}
