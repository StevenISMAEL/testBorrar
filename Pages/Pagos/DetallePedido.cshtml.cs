using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;
using Pagos.Web.Models;

namespace Pagos.Web.Pages.Pagos
{
    public class DetallePedidoModel : PageModel
    {
        public PedidoDto Pedido { get; set; }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var token = HttpContext.Session.GetString("jwt");
            var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await http.GetAsync("api/Pedidos/MisPedidos");

            if (!response.IsSuccessStatusCode) return RedirectToPage("MisPedidos");

            var json = await response.Content.ReadAsStringAsync();
            Pedido = JsonSerializer.Deserialize<PedidoDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return Page();
        }
    }
}
