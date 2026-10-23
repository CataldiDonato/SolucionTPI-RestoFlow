using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class ProductoEndpoints
    {
        public static void MapProductoEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/productos")
                              .WithTags("Productos")
                              .RequireAuthorization();

            // Consultar: cualquier usuario logueado (el mozo los necesita para tomar pedidos). ABM: solo administrador.
            var escritura = group.MapGroup("").RequireAuthorization(Roles.Administrador);


            group.MapGet("/", async (string? nombre, int? categoriaId, string? tipo, IProductoService productoService) =>
            {
                var productos = await productoService.GetAllAsync();

                // Filtro por nombre (busca que lo contenga, sin importar mayúsculas)
                if (!string.IsNullOrWhiteSpace(nombre))
                    productos = productos.Where(p => p.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));

                // Filtro por categoría
                if (categoriaId.HasValue)
                    productos = productos.Where(p => p.CategoriaId == categoriaId.Value);

                // Filtro por tipo ("Plato" o "Bebida")
                if (!string.IsNullOrWhiteSpace(tipo))
                    productos = productos.Where(p => p.Tipo.Equals(tipo, StringComparison.OrdinalIgnoreCase));

                return Results.Ok(productos);
            })
            .WithName("GetAllProductos")
            .Produces(StatusCodes.Status200OK)
            .WithOpenApi();

            group.MapGet("/{id}", async (int id, IProductoService productoService) =>
            {
                var producto = await productoService.GetByIdAsync(id);
                return producto is not null ? Results.Ok(producto) : Results.NotFound();
            })
            .WithName("GetProducto")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            escritura.MapPost("/", async (CrearProductoDTO dto, IProductoService productoService) =>
            {
                var creada = await productoService.CreateAsync(dto);
                return Results.Created($"/api/productos/{creada.Id}", creada);
            })
            .WithName("CreateProducto")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            escritura.MapPut("/{id}", async (int id, ProductoDTO dto, IProductoService productoService) =>
            {
                var actualizada = await productoService.UpdateAsync(id, dto);
                return actualizada ? Results.NoContent() : Results.NotFound();
            })
            .WithName("UpdateProducto")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            escritura.MapDelete("/{id}", async (int id, IProductoService productoService) =>
            {
                var eliminada = await productoService.DeleteAsync(id);
                return eliminada ? Results.NoContent() : Results.NotFound();
            })
            .WithName("DeleteProducto")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            ;

            escritura.MapPut("/{id}/precio", async (int id, decimal nuevoPrecio, IProductoService productoService) =>
            {
                if (nuevoPrecio <= 0)
                    return Results.BadRequest("El precio debe ser mayor a 0.");

                var actualizado = await productoService.UpdatePriceAsync(id, nuevoPrecio);
                return actualizado ? Results.NoContent() : Results.NotFound();
            })
            .WithName("UpdatePrecioProducto")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();

        }
    }
}
