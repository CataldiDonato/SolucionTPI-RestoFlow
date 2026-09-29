using Application.Services;
using DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;


namespace WebAPI
{
    public static class ComandaEndpoints
    {
        public static void MapComandaEndpoints(this IEndpointRouteBuilder app)
        {
            // 1. Agrupamos las rutas bajo /api/comandas y le exigimos Token de Seguridad
            var group = app.MapGroup("/api/comandas").RequireAuthorization();

            // GET: Obtener todas las comandas (para la grilla principal)
            group.MapGet("/", async (IComandaServices comandaService) =>
            {
                var comandas = await comandaService.GetAllAsync();
                return Results.Ok(comandas);
            });

            // GET: Obtener una comanda específica por su ID (para abrir el formulario de edición)
            group.MapGet("/{id}", async (int id, IComandaServices comandaService) =>
            {
                var comanda = await comandaService.GetByIdAsync(id);
                return comanda != null ? Results.Ok(comanda) : Results.NotFound();
            });

            // POST: Crear nueva comanda (MAESTRO / DETALLE)
            group.MapPost("/", async (CrearComandaDTO dto, ClaimsPrincipal user, IComandaServices comandaService, IMesaService mesaService) =>
            {
                // El mozo es el usuario logueado: se toma del token, no se confía en lo que manda el cliente
                if (int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var idMozo))
                    dto.IdMozo = idMozo;

                // Validamos la mesa antes de insertar (si no, SQL tira error de FK)
                if (await mesaService.GetByIdAsync(dto.IdMesa) is null)
                    return Results.BadRequest($"La mesa {dto.IdMesa} no existe.");

                // El 'dto' que llega desde la web debe contener la lista de DetalleComandaDTO
                var creada = await comandaService.CreateAsync(dto);
                return Results.Created($"/api/comandas/{creada.Id}", creada);
            });

            // PUT: Actualizar comanda y sus detalles
            group.MapPut("/{id}", async (int id, ComandaDTO dto, IComandaServices comandaService) =>
            {
                var actualizado = await comandaService.UpdateAsync(id, dto);
                return actualizado ? Results.NoContent() : Results.NotFound();
            });

            // --- COCINA ---
            var cocina = new AuthorizeAttribute { Roles = "Cocinero,Administrador" };

            // GET: Comandas abiertas con sus platos (nombre, descripción, cantidad y estado)
            // Lo usa la cocina para trabajar y el mozo para ver qué platos están listos para retirar
            group.MapGet("/cocina", async (IComandaServices comandaService) =>
            {
                var comandas = await comandaService.GetComandasCocinaAsync();
                return Results.Ok(comandas);
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Cocinero,Mozo,Administrador" });

            // PUT: Cambiar el estado de un plato. El cocinero es el usuario logueado.
            group.MapPut("/{comandaId}/detalles/{productoId}/estado", async (int comandaId, int productoId, CambiarEstadoDetalleDTO dto,
                ClaimsPrincipal user, IDetalleComandaServices detalleService) =>
            {
                int? idCocinero = int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

                var actualizado = await detalleService.CambiarEstadoPlatoAsync(comandaId, productoId, dto.NuevoEstado, idCocinero);
                return actualizado ? Results.NoContent() : Results.NotFound();
            })
            .RequireAuthorization(cocina);

            // DELETE: Eliminar comanda
            group.MapDelete("/{id}", async (int id, IComandaServices comandaService) =>
            {
                var eliminado = await comandaService.DeleteAsync(id);
                return eliminado ? Results.NoContent() : Results.NotFound();
            });
        }
    }
}