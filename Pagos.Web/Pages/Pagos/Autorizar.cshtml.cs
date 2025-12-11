using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pagos.Web.Models;


namespace Pagos.Web.Pages.Pagos
{
    public class AutorizarModel : PageModel
    {
        private readonly HttpClient _pedidosClient;

        public AutorizarModel(IHttpClientFactory httpClientFactory)
        {
            // Usa nombres de clientes configurados en Program.cs
            _pedidosClient = httpClientFactory.CreateClient("ApiPedidos");
        }

        public List<PagoAdminDto> Pagos { get; set; } = new();
       
        public async Task OnGetAsync()
        {
            var pagos = await _pedidosClient.GetFromJsonAsync<List<PagoAdminDto>>("api/Pagos");

            if (pagos != null)
                Pagos = pagos;
        }

        public async Task<IActionResult> OnPostAsync(List<int> autorizados)
        {
            foreach (var pedidoId in autorizados)
            {
                await _pedidosClient.PutAsJsonAsync($"api/pedidos/{pedidoId}/autorizar", 
                    new { Autorizado = true });
            }

            return RedirectToPage();

        }
    }
}
