using System.Xml.Serialization;

namespace Domain.Model
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contrasenia { get; set; } = string.Empty;
        public RolUsuario Rol { get; set; }

        public void nombre(string nombre)
        {
            Nombre = nombre;
        }

        public void email(string email)
        {
            Email = email;
        }

        public void contrasenia(string contrasenia)
        {
            Contrasenia = contrasenia;
        }

        public void rol(RolUsuario rol)
        {
            Rol = rol;
        }


        // Relaciones
        public ICollection<Comanda> Comandas { get; set; } = new List<Comanda>();
        public ICollection<DetalleComanda> DetallesComanda { get; set; } = new List<DetalleComanda>();
    }
}