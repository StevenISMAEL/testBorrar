using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;

namespace Pagos.Web.Pages.Pagos
{
    public class ActualizarPedidoModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public ActualizarPedidoModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiPedidos");
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [TempData]
        public string? Mensaje { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var response = await _httpClient.PutAsync(
                 $"api/Pedidos/{Id}/estado",
                 JsonContent.Create("Pagado")
            );


            if (response.IsSuccessStatusCode)
            {
                Mensaje = "Estado del pedido actualizado correctamente.";
                return RedirectToPage("Index");
            }

            Mensaje = "Error al actualizar el estado del pedido.";
            return RedirectToPage("Index");
        }
    }
}
