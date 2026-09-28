using Application.Services;
using DTOs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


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
            group.MapPost("/", async (CrearComandaDTO dto, IComandaServices comandaService) =>
            {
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

            // DELETE: Eliminar comanda
            group.MapDelete("/{id}", async (int id, IComandaServices comandaService) =>
            {
                var eliminado = await comandaService.DeleteAsync(id);
                return eliminado ? Results.NoContent() : Results.NotFound();
            });
        }
    }
}