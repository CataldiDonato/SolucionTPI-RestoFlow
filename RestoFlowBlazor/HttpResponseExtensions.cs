using System.Net;

namespace RestoFlowBlazor
{
    public static class HttpResponseExtensions
    {
        // Devuelve el mensaje de error que manda la API (validaciones de negocio) o uno genérico
        public static async Task<string> LeerErrorAsync(this HttpResponseMessage response, string mensajePorDefecto)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return "La sesión expiró. Volvé a iniciar sesión.";
            if (response.StatusCode == HttpStatusCode.Forbidden)
                return "Tu perfil no tiene permiso para realizar esta acción.";

            var detalle = await response.Content.ReadAsStringAsync();
            return !string.IsNullOrWhiteSpace(detalle) && detalle.Length < 500 && !detalle.TrimStart().StartsWith("{")
                ? detalle.Trim('"')
                : mensajePorDefecto;
        }
    }
}
