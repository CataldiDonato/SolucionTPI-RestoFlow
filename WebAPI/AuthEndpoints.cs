using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class AuthEndpoints
    {
        // El "this IEndpointRouteBuilder" es obligatorio para que Minimal APIs lo detecte
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/auth/login", async (LoginRequestDTO request, IUsuarioService usuarioService, TokenService tokenService) =>
            {
                var usuario = await usuarioService.LoginAsync(request);
                
                if (usuario == null)
                {
                    return Results.Unauthorized();
                }

                var token = tokenService.GenerarToken(usuario);
                return Results.Ok(new { Token = token, Usuario = usuario });
            });
        }
    }
}