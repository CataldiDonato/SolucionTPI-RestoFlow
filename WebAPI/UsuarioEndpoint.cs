using Application.Services;
using DTOs;
using Microsoft.AspNetCore.Authorization;

namespace WebAPI
{
    public static class UsuarioEndpoints
    {
        public static void MapUsuarioEndpoints(this IEndpointRouteBuilder app)
        {
            // 1. Agrupamos todas las rutas que empiecen con /api/usuarios
            // 2. Le ponemos EL CANDADO: Solo entra quien tenga token válido Y el rol "Administrador"
            var group = app.MapGroup("/api/usuarios")
                           .WithTags("Usuarios")
                           .RequireAuthorization(Roles.Administrador);

            // GET: /api/usuarios (Listar todos)
            group.MapGet("/", async (IUsuarioService usuarioService) =>
            {
                var usuarios = await usuarioService.GetAllAsync();
                return Results.Ok(usuarios);
            });

            // GET: /api/usuarios/{id} (Buscar por ID)
            group.MapGet("/{id}", async (int id, IUsuarioService usuarioService) =>
            {
                var usuario = await usuarioService.GetByIdAsync(id);
                return usuario is not null ? Results.Ok(usuario) : Results.NotFound();
            });

            // POST: /api/usuarios (Crear nuevo)
            group.MapPost("/", async (CrearUsuarioDTO dto, IUsuarioService usuarioService) =>
            {
                var nuevoUsuario = await usuarioService.CreateAsync(dto);
                // Retorna 201 Created y la ruta para consultarlo
                return Results.Created($"/api/usuarios/{nuevoUsuario.Id}", nuevoUsuario);
            });

            // PUT: /api/usuarios/{id} (Modificar existente)
            group.MapPut("/{id}", async (int id, UsuarioDTO dto, IUsuarioService usuarioService) =>
            {
                if (id != dto.Id) return Results.BadRequest("El ID de la ruta no coincide con el del objeto.");

                var actualizado = await usuarioService.UpdateAsync(id, dto);
                return actualizado ? Results.NoContent() : Results.NotFound();
            });

            // DELETE: /api/usuarios/{id} (Eliminar)
            group.MapDelete("/{id}", async (int id, IUsuarioService usuarioService) =>
            {
                var eliminado = await usuarioService.DeleteAsync(id);
                return eliminado ? Results.NoContent() : Results.NotFound();
            });
        }
    }
}