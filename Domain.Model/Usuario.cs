namespace Domain.Model
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contrasenia { get; set; } = string.Empty;
        public RolUsuario Rol { get; set; }

        // Relaciones
        public ICollection<Comanda> Comandas { get; set; } = new List<Comanda>();
        public ICollection<DetalleComanda> DetallesComanda { get; set; } = new List<DetalleComanda>();
    }
}