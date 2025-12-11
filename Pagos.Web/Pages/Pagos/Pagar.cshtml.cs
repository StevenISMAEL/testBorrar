using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;

namespace Pagos.Web.Pages.Pagos
{
    public class PagarModel : PageModel
    {
        private readonly HttpClient _api;

        public PagarModel(IHttpClientFactory factory)
        {
            _api = factory.CreateClient("ApiPedidos");
        }

        [BindProperty(SupportsGet = true)]
        public int IdPedido { get; set; }

        public bool Exito { get; set; }
        public string? Error { get; set; }

        public async Task OnGetAsync()
        {
            var token = HttpContext.Session.GetString("jwt");
            _api.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _api.PutAsync($"api/Pedidos/Pagar/{IdPedido}", null);

            Exito = response.IsSuccessStatusCode;

            if (!Exito)
                Error = "No se pudo pagar el pedido.";
        }
    }
}
