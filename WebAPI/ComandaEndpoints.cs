using Application.Services;
using DTOs;
using System.Security.Claims;

namespace WebAPI
{
    public static class ComandaEndpoints
    {
        public static void MapComandaEndpoints(this IEndpointRouteBuilder app)
        {
            // 1. Agrupamos las rutas bajo /api/comandas y le exigimos Token de Seguridad
            var group = app.MapGroup("/api/comandas").WithTags("Comandas").RequireAuthorization();

            // Lo que es atención de mesas (maestro/detalle) lo usan el mozo y el administrador
            var salon = group.MapGroup("").RequireAuthorization(Roles.Salon);

            // GET: Obtener todas las comandas (para la grilla principal)
            salon.MapGet("/", async (IComandaServices comandaService) =>
            {
                var comandas = await comandaService.GetAllAsync();
                return Results.Ok(comandas);
            });

            // GET: Medios de pago disponibles para cobrar
            salon.MapGet("/medios-de-pago", async (IComandaServices comandaService) =>
                Results.Ok(await comandaService.GetMediosDePagoAsync()));

            // GET: Obtener una comanda específica por su ID (para abrir el formulario de edición)
            salon.MapGet("/{id:int}", async (int id, IComandaServices comandaService) =>
            {
                var comanda = await comandaService.GetByIdAsync(id);
                return comanda != null ? Results.Ok(comanda) : Results.NotFound();
            });

            // GET: Detalle (líneas de productos) de una comanda
            salon.MapGet("/{id:int}/detalles", async (int id, IComandaServices comandaService) =>
                Results.Ok(await comandaService.GetDetallesByComandaIdAsync(id)));

            // POST: Crear nueva comanda (MAESTRO / DETALLE)
            salon.MapPost("/", async (CrearComandaDTO dto, ClaimsPrincipal user, IComandaServices comandaService, IMesaService mesaService) =>
            {
                // El mozo es el usuario logueado: se toma del token, no se confía en lo que manda el cliente
                if (int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var idMozo))
                    dto.IdMozo = idMozo;

                // Validamos la mesa antes de insertar (si no, SQL tira error de FK)
                if (await mesaService.GetByIdAsync(dto.IdMesa) is null)
                    return Results.BadRequest($"La mesa {dto.IdMesa} no existe.");

                var creada = await comandaService.CreateAsync(dto);
                return Results.Created($"/api/comandas/{creada.Id}", creada);
            });

            // PUT: Actualizar el maestro (cambio de mesa)
            salon.MapPut("/{id:int}", async (int id, ComandaDTO dto, IComandaServices comandaService, IMesaService mesaService) =>
            {
                if (await mesaService.GetByIdAsync(dto.IdMesa) is null)
                    return Results.BadRequest($"La mesa {dto.IdMesa} no existe.");

                var actualizado = await comandaService.UpdateAsync(id, dto);
                return actualizado ? Results.NoContent() : Results.NotFound();
            });

            // DELETE: Eliminar comanda (no se pueden borrar las cobradas)
            salon.MapDelete("/{id:int}", async (int id, IComandaServices comandaService) =>
            {
                var eliminado = await comandaService.DeleteAsync(id);
                return eliminado ? Results.NoContent() : Results.NotFound();
            });

            // --- DETALLE de una comanda abierta ---

            // POST: Agregar un producto
            salon.MapPost("/{id:int}/detalles", async (int id, AgregarDetalleDTO dto, IComandaServices comandaService) =>
            {
                var agregado = await comandaService.AgregarProductoAComanda(id, dto.IdProducto, dto.Cantidad);
                return agregado ? Results.NoContent() : Results.NotFound();
            });

            // PUT: Cambiar la cantidad de un producto
            salon.MapPut("/{id:int}/detalles/{productoId:int}", async (int id, int productoId, ModificarCantidadDTO dto, IComandaServices comandaService) =>
            {
                var actualizado = await comandaService.ModificarCantidadAsync(id, productoId, dto.Cantidad);
                return actualizado ? Results.NoContent() : Results.NotFound();
            });

            // DELETE: Quitar un producto
            salon.MapDelete("/{id:int}/detalles/{productoId:int}", async (int id, int productoId, IComandaServices comandaService) =>
            {
                var eliminado = await comandaService.QuitarProductoAsync(id, productoId);
                return eliminado ? Results.NoContent() : Results.NotFound();
            });

            // PUT: Cobrar la comanda (pasa a Pagada con el medio de pago elegido)
            salon.MapPut("/{id:int}/cerrar", async (int id, CerrarComandaDTO dto, IComandaServices comandaService) =>
            {
                var cerrada = await comandaService.CerrarComandaAsync(id, dto.IdMedioDePago);
                return cerrada ? Results.NoContent() : Results.NotFound();
            });

            // PUT: Cancelar la comanda
            salon.MapPut("/{id:int}/cancelar", async (int id, IComandaServices comandaService) =>
            {
                var cancelada = await comandaService.CancelarComandaAsync(id);
                return cancelada ? Results.NoContent() : Results.NotFound();
            });

            // --- COCINA ---

            // GET: Comandas abiertas con sus platos (nombre, descripción, cantidad y estado)
            // Lo usa la cocina para trabajar y el mozo para ver qué platos están listos para retirar
            group.MapGet("/cocina", async (IComandaServices comandaService) =>
            {
                var comandas = await comandaService.GetComandasCocinaAsync();
                return Results.Ok(comandas);
            })
            .RequireAuthorization(Roles.Todos);

            // PUT: Cambiar el estado de un plato. El cocinero es el usuario logueado.
            group.MapPut("/{comandaId:int}/detalles/{productoId:int}/estado", async (int comandaId, int productoId, CambiarEstadoDetalleDTO dto,
                ClaimsPrincipal user, IDetalleComandaServices detalleService) =>
            {
                int? idCocinero = int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

                var actualizado = await detalleService.CambiarEstadoPlatoAsync(comandaId, productoId, dto.NuevoEstado, idCocinero);
                return actualizado ? Results.NoContent() : Results.NotFound();
            })
            .RequireAuthorization(Roles.Cocina);
        }
    }
}
