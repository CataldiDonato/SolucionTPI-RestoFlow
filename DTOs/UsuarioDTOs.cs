using Domain.Model;

namespace DTOs
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string nombre { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;
        public RolUsuario rol { get; set; } 
    }

    public class CrearUsuarioDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contrasenia { get; set; } = string.Empty;
        public RolUsuario Rol { get; set; }
    }
    public class LoginRequestDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Contrasenia { get; set; } = string.Empty;
    }
}