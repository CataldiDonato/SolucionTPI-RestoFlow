namespace DTOs
{
    // Respuesta de POST /api/auth/login
    public class LoginResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public UsuarioDTO? Usuario { get; set; }
    }
}
