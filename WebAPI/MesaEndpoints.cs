using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class MesaEndpoints
    {
        public static void MapMesaEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/mesas")
                              .WithTags("Mesas")
                              .RequireAuthorization();

            // Consultar mesas: cualquier usuario logueado. Altas/bajas/modificaciones: administrador y mozo.
            var escritura = group.MapGroup("").RequireAuthorization(Roles.Salon);

            group.MapGet("/", async (IMesaService mesaService) =>
            {
                var mesas = await mesaService.GetAllAsync();
                return Results.Ok(mesas);
            })
            .WithName("GetAllMesas")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            
            ;

            group.MapGet("/{id}", async (int id, IMesaService mesaService) =>
            {
                var mesa = await mesaService.GetByIdAsync(id);
                return mesa is not null ? Results.Ok(mesa) : Results.NotFound();
            })
            .WithName("GetMesa")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            escritura.MapPost("/", async (CrearMesaDTO dto, IMesaService mesaService) =>
            {
                var creada = await mesaService.CreateAsync(dto);
                return Results.Created($"/api/mesas/{creada.Id}", creada);
            })
            .WithName("CreateMesa")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            escritura.MapPut("/{id}", async (int id, MesaDTO dto, IMesaService mesaService) =>
            {
                var actualizada = await mesaService.UpdateAsync(id, dto);
                return actualizada ? Results.NoContent() : Results.NotFound();
            })
            .WithName("UpdateMesa")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            escritura.MapDelete("/{id}", async (int id, IMesaService mesaService) =>
            {
                var eliminada = await mesaService.DeleteAsync(id);
                return eliminada ? Results.NoContent() : Results.NotFound();
            })
            .WithName("DeleteMesa")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;
        }
    }
}