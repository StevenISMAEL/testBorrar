using Pagos.Web.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Pagos.Web.Services
{
    public class PedidoApiService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly AuthService _auth;

        public PedidoApiService(IHttpClientFactory clientFactory, AuthService auth)
        {
            _clientFactory = clientFactory;
            _auth = auth;
        }

        private HttpClient CreateClient()
        {
            var client = _clientFactory.CreateClient("ApiPedidos");
            var token = _auth.GetToken();

            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        public async Task<List<PedidoDto>> MisPedidos()
        {
            var client = CreateClient();
            return await client.GetFromJsonAsync<List<PedidoDto>>("api/Pedidos/MisPedidos")
                ?? new List<PedidoDto>();
        }

        public async Task<PedidoDto> ObtenerPedido(int id)
        {
            var client = CreateClient();
            return await client.GetFromJsonAsync<PedidoDto>($"api/Pedidos/{id}")
                ?? new PedidoDto();
        }

        public async Task<bool> PagarPedido(int id)
        {
            var client = CreateClient();
            var response = await client.PutAsync($"api/Pedidos/Pagar/{id}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CrearPedido(CrearPedidoDto dto)
        {
            var client = CreateClient();
            var response = await client.PostAsJsonAsync("api/Pedidos/Crear", dto);
            return response.IsSuccessStatusCode;
        }
    }
}
