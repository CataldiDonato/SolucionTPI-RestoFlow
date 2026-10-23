using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace API.Clients
{
    // Error devuelto por la API (validaciones de negocio, permisos, sesión vencida, etc.)
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public ApiException(HttpStatusCode statusCode, string mensaje) : base(mensaje)
        {
            StatusCode = statusCode;
        }
    }

    // Cliente HTTP compartido por todos los ApiClient. Guarda el token JWT de la sesión
    // y lo manda en el header Authorization de cada pedido.
    public static class ApiClient
    {
        // Se puede cambiar con la variable de entorno RESTOFLOW_API_URL
        public static string BaseUrl { get; } =
            Environment.GetEnvironmentVariable("RESTOFLOW_API_URL") ?? "https://localhost:7132/";

        private static readonly HttpClient _http = new()
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };

        public static string? Token { get; private set; }

        public static void EstablecerToken(string? token)
        {
            Token = token;
            _http.DefaultRequestHeaders.Authorization =
                string.IsNullOrEmpty(token) ? null : new AuthenticationHeaderValue("Bearer", token);
        }

        // GET que devuelve null si el recurso no existe (404)
        internal static async Task<T?> GetAsync<T>(string url)
        {
            using var response = await EnviarAsync(() => _http.GetAsync(url)).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.NotFound) return default;
            await VerificarAsync(response).ConfigureAwait(false);
            return await response.Content.ReadFromJsonAsync<T>().ConfigureAwait(false);
        }

        internal static async Task<List<T>> GetListAsync<T>(string url)
        {
            return await GetAsync<List<T>>(url).ConfigureAwait(false) ?? new List<T>();
        }

        // POST que devuelve el objeto creado
        internal static async Task<TResult> PostAsync<TResult>(string url, object body)
        {
            using var response = await EnviarAsync(() => _http.PostAsJsonAsync(url, body)).ConfigureAwait(false);
            await VerificarAsync(response).ConfigureAwait(false);
            return (await response.Content.ReadFromJsonAsync<TResult>().ConfigureAwait(false))!;
        }

        // POST / PUT / DELETE sin respuesta: true si salió bien, false si no existe (404)
        internal static async Task<bool> SendAsync(HttpMethod method, string url, object? body = null)
        {
            using var request = new HttpRequestMessage(method, url);
            if (body != null) request.Content = JsonContent.Create(body);

            using var response = await EnviarAsync(() => _http.SendAsync(request)).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.NotFound) return false;
            await VerificarAsync(response).ConfigureAwait(false);
            return true;
        }

        private static async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> pedido)
        {
            try
            {
                return await pedido().ConfigureAwait(false);
            }
            catch (HttpRequestException)
            {
                throw new ApiException(HttpStatusCode.ServiceUnavailable,
                    $"No se pudo conectar con la API ({BaseUrl}). Verificá que el proyecto WebAPI esté en ejecución.");
            }
            catch (TaskCanceledException)
            {
                throw new ApiException(HttpStatusCode.RequestTimeout, "La API tardó demasiado en responder.");
            }
        }

        // Traduce los códigos de error HTTP a mensajes para el usuario
        private static async Task VerificarAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;

            string detalle = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            string mensaje = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "La sesión expiró o no es válida. Cerrá sesión y volvé a ingresar.",
                HttpStatusCode.Forbidden => "Tu perfil de usuario no tiene permiso para realizar esta acción.",
                _ when !string.IsNullOrWhiteSpace(detalle) && detalle.Length < 500 => detalle.Trim('"'),
                _ => $"La API respondió con un error ({(int)response.StatusCode})."
            };
            throw new ApiException(response.StatusCode, mensaje);
        }
    }
}
