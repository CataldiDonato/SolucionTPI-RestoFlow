using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net.Http.Headers;

namespace RestoFlow.Web
{
    public class JwtAuthorizationHandler : DelegatingHandler
    {
        private readonly ProtectedSessionStorage _sessionStorage;

        public JwtAuthorizationHandler(ProtectedSessionStorage sessionStorage)
        {
            _sessionStorage = sessionStorage;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                var tokenResult = await _sessionStorage.GetAsync<string>("authToken");
                if (tokenResult.Success && !string.IsNullOrEmpty(tokenResult.Value))
                {
                    // Le pega el token al encabezado de la petición
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResult.Value);
                }
            }
            catch
            {
                // Silencioso durante el prerenderizado
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}