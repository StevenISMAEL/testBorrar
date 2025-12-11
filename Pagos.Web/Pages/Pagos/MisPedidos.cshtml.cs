using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;
using Pagos.Web.Models;

namespace Pagos.Web.Pages.Pagos
{
    public class MisPedidosModel : PageModel
    {
        public List<PedidoDto>? Pedidos { get; set; }
        private static readonly JsonSerializerOptions _jsonOptions =
             new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        
        public async Task OnGetAsync()
        {
            var token = HttpContext.Session.GetString("jwt");
            var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await http.GetAsync("api/Pedidos/MisPedidos")?? new();
            var json = await response.Content.ReadAsStringAsync();
            Pedidos = JsonSerializer.Deserialize<List<PedidoDto>>(json, _jsonOptions);

        }
    }
}
