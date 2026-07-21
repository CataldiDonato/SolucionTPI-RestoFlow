using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class ReservaEndpoints
    {
        public static void MapReservaEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/reservas").WithTags("Reservas");

            group.MapGet("/", async (IReservaService reservaService) =>
            {
                var reservas = await reservaService.GetAllAsync();
                return Results.Ok(reservas);
            });

            group.MapGet("/{id}", async (int id, IReservaService reservaService) =>
            {
                var reserva = await reservaService.GetByIdAsync(id);
                return reserva is not null ? Results.Ok(reserva) : Results.NotFound();
            });

            group.MapPost("/", async (CrearReservaDTO dto, IReservaService reservaService) =>
            {
                var creada = await reservaService.CreateAsync(dto);
                return Results.Created($"/api/reservas/{creada.Id}", creada);
            });

            group.MapPut("/{id}", async (int id, ReservaDTO dto, IReservaService reservaService) =>
            {
                var actualizada = await reservaService.UpdateAsync(id, dto);
                return actualizada ? Results.NoContent() : Results.NotFound();
            });

            group.MapDelete("/{id}", async (int id, IReservaService reservaService) =>
            {
                var eliminada = await reservaService.DeleteAsync(id);
                return eliminada ? Results.NoContent() : Results.NotFound();
            });
        }
    }
}