using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class CategoriaEndpoints
    {
        public static void MapCategoriaEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/categorias")
                              .WithTags("Categorias")
                              .RequireAuthorization();


            group.MapGet("/", async (ICategoriaService categoriaService) =>
            {
                var categorias = await categoriaService.GetAllAsync();
                return Results.Ok(categorias);
            })
            .WithName("GetAllCategorias")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            group.MapGet("/{id}", async (int id, ICategoriaService categoriaService) =>
            {
                var categoria = await categoriaService.GetByIdAsync(id);
                return categoria is not null ? Results.Ok(categoria) : Results.NotFound();
            })
            .WithName("GetCategoria")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            group.MapPost("/", async (CrearCategoriaDTO dto, ICategoriaService categoriaService) =>
            {
                var creada = await categoriaService.CreateAsync(dto);
                return Results.Created($"/api/categorias/{creada.Id}", creada);
            })
            .WithName("CreateCategoria")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            group.MapPut("/{id}", async (int id, CategoriaDTO dto, ICategoriaService categoriaService) =>
            {
                var actualizada = await categoriaService.UpdateAsync(id, dto);
                return actualizada ? Results.NoContent() : Results.NotFound();
            })
            .WithName("UpdateCategoria")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            group.MapDelete("/{id}", async (int id, ICategoriaService categoriaService) =>
            {
                var eliminada = await categoriaService.DeleteAsync(id);
                return eliminada ? Results.NoContent() : Results.NotFound();
            })
            .WithName("DeleteCategoria")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;
        }
    }
}
