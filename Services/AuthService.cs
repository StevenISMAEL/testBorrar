namespace Pagos.Web.Services
{
    public class AuthService
    {
        private readonly IHttpContextAccessor _http;

        public AuthService(IHttpContextAccessor http)
        {
            _http = http;
        }

        public string GetToken()
        {
            return _http.HttpContext.Session.GetString("jwt");
        }
    }

}
