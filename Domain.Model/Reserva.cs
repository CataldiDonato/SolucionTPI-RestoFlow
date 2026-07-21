namespace Domain.Model
{
    public class Reserva
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
        public EstadoReserva Estado { get; set; }
        public string? MotivoCancelacion { get; set; } // Opcional

        // Relación Muchos a Muchos con Mesa
        public ICollection<Mesa> Mesas { get; set; } = new List<Mesa>();
    }
}