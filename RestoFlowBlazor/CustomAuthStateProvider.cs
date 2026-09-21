using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace RestoFlow.Web
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly ProtectedSessionStorage _sessionStorage;
        private readonly ClaimsPrincipal _anonimo = new(new ClaimsIdentity());

        public CustomAuthStateProvider(ProtectedSessionStorage sessionStorage)
        {
            _sessionStorage = sessionStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                // Buscamos si hay un token guardado en la sesión del navegador
                var tokenResult = await _sessionStorage.GetAsync<string>("authToken");
                var token = tokenResult.Success ? tokenResult.Value : null;

                if (string.IsNullOrWhiteSpace(token))
                    return new AuthenticationState(_anonimo);

                // Si hay token, lo desencriptamos para leer los Claims (Nombre, Email, Rol)
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var identity = new ClaimsIdentity(jwt.Claims, "jwt");
                var user = new ClaimsPrincipal(identity);

                return new AuthenticationState(user);
            }
            catch
            {
                // Si ocurre un error (ej. durante el prerenderizado inicial), devolvemos anónimo
                return new AuthenticationState(_anonimo);
            }
        }

        public async Task MarcarUsuarioComoLogueado(string token)
        {
            await _sessionStorage.SetAsync("authToken", token);
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var identity = new ClaimsIdentity(jwt.Claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            // Le avisa a toda la página web que cambie la pantalla al modo logueado
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public async Task MarcarUsuarioComoDeslogueado()
        {
            await _sessionStorage.DeleteAsync("authToken");
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonimo)));
        }
    }
}