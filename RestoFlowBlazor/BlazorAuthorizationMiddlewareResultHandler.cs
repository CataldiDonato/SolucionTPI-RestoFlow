using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace RestoFlow.Web
{
    // Cuando se entra a una página con [Authorize] escribiendo la URL o con F5, el servidor
    // evalúa el atributo ANTES de que arranque Blazor. Como la sesión vive en el token del
    // navegador (no en una cookie), el servidor no sabe quién es el usuario y explotaba con 500.
    // Este handler deja pasar el pedido y la decisión la toma Blazor (AuthorizeRouteView),
    // que sí lee el token desde CustomAuthStateProvider.
    public class BlazorAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
    {
        public Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
        {
            return next(context);
        }
    }
}
