using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Pagos.Web.Pages
{
    public class LoginModel : PageModel
    {

        [BindProperty] public string Usuario { get; set; }
        [BindProperty] public string Contrasena { get; set; }
        public string Error { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var http = new HttpClient();
            var loginData = new { usuario = Usuario, contrasena = Contrasena };
            var content = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");

            var response = await http.PostAsync("https://localhost:7215/api/Auth/Login", content);

            if (!response.IsSuccessStatusCode)
            {
                Error = "Credenciales inválidas";
                return Page();
            }

            var json = await response.Content.ReadAsStringAsync();
            var token = JsonDocument.Parse(json).RootElement.GetProperty("token").GetString();

            HttpContext.Session.SetString("jwt", token);
            return RedirectToPage("/Pagos/Crear");
        }
    }
}