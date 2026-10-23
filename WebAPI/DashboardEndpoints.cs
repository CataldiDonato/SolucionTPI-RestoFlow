using Application.Services;

namespace WebAPI
{
    public static class DashboardEndpoints
    {
        public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
        {
            // Resumen del día (mesas ocupadas, ventas, pedidos en cocina, reservas)
            app.MapGet("/api/dashboard", async (IDashboardService dashboardService) =>
                Results.Ok(await dashboardService.GetResumenDiarioAsync()))
               .WithTags("Dashboard")
               .RequireAuthorization(Roles.Salon);
        }
    }
}
