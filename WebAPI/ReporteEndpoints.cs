using Application.Services;

namespace WebAPI
{
    public static class ReporteEndpoints
    {
        public static void MapReporteEndpoints(this IEndpointRouteBuilder app)
        {
            // Los reportes de ventas son solo para el administrador
            var group = app.MapGroup("/api/reportes")
                           .WithTags("Reportes")
                           .RequireAuthorization(Roles.Administrador);

            // GET /api/reportes/ventas-por-dia?desde=2026-10-01&hasta=2026-10-31
            group.MapGet("/ventas-por-dia", async (DateTime? desde, DateTime? hasta, IReporteService reporteService) =>
            {
                var (d, h) = RangoPorDefecto(desde, hasta);
                return Results.Ok(await reporteService.GetVentasPorDiaAsync(d, h));
            });

            // GET /api/reportes/productos-mas-vendidos?desde=...&hasta=...&top=10
            group.MapGet("/productos-mas-vendidos", async (DateTime? desde, DateTime? hasta, int? top, IReporteService reporteService) =>
            {
                var (d, h) = RangoPorDefecto(desde, hasta);
                return Results.Ok(await reporteService.GetProductosMasVendidosAsync(d, h, top ?? 10));
            });
        }

        // Si no se indica rango, se toman los últimos 30 días
        private static (DateTime, DateTime) RangoPorDefecto(DateTime? desde, DateTime? hasta)
        {
            var h = hasta ?? DateTime.Today;
            var d = desde ?? h.AddDays(-29);
            return (d, h);
        }
    }
}
