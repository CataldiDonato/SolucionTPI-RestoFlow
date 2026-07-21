using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class MesaEndpoints
    {
        public static void MapMesaEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/mesas").WithTags("Mesas");

            group.MapGet("/", async (IMesaService mesaService) =>
            {
                var mesas = await mesaService.GetAllAsync();
                return Results.Ok(mesas);
            });

            group.MapGet("/{id}", async (int id, IMesaService mesaService) =>
            {
                var mesa = await mesaService.GetByIdAsync(id);
                return mesa is not null ? Results.Ok(mesa) : Results.NotFound();
            });

            group.MapPost("/", async (CrearMesaDTO dto, IMesaService mesaService) =>
            {
                var creada = await mesaService.CreateAsync(dto);
                return Results.Created($"/api/mesas/{creada.Id}", creada);
            });

            group.MapPut("/{id}", async (int id, MesaDTO dto, IMesaService mesaService) =>
            {
                var actualizada = await mesaService.UpdateAsync(id, dto);
                return actualizada ? Results.NoContent() : Results.NotFound();
            });

            group.MapDelete("/{id}", async (int id, IMesaService mesaService) =>
            {
                var eliminada = await mesaService.DeleteAsync(id);
                return eliminada ? Results.NoContent() : Results.NotFound();
            });
        }
    }
}