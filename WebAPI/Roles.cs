using Microsoft.AspNetCore.Authorization;

namespace WebAPI
{
    // Perfiles de usuario usados para autorizar los endpoints (coinciden con el enum RolUsuario)
    public static class Roles
    {
        public static readonly AuthorizeAttribute Administrador = new() { Roles = "Administrador" };
        public static readonly AuthorizeAttribute Salon = new() { Roles = "Administrador,Mozo" };
        public static readonly AuthorizeAttribute Cocina = new() { Roles = "Administrador,Cocinero" };
        public static readonly AuthorizeAttribute Todos = new() { Roles = "Administrador,Mozo,Cocinero" };
    }
}
