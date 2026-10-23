using Microsoft.EntityFrameworkCore;

namespace WebAPI
{
    // Convierte las validaciones del dominio/servicios en respuestas 400 con un mensaje legible,
    // para que las interfaces (escritorio y web) puedan mostrárselo al usuario.
    public static class ManejoDeErrores
    {
        public static IApplicationBuilder UseManejoDeErrores(this IApplicationBuilder app)
        {
            return app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    await EscribirError(context, StatusCodes.Status400BadRequest, ex.Message);
                }
                catch (DbUpdateException)
                {
                    await EscribirError(context, StatusCodes.Status409Conflict,
                        "No se pudo guardar el cambio porque hay otros datos relacionados con este registro.");
                }
            });
        }

        private static async Task EscribirError(HttpContext context, int status, string mensaje)
        {
            if (context.Response.HasStarted) return;
            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync(mensaje);
        }
    }
}
