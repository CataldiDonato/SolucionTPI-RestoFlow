namespace Domain.Model
{
    public class Mesa
    {
        public int Id { get; set; }
        public int Capacidad { get; set; }

        // Relaciones
        public ICollection<Comanda> Comandas { get; set; } = new List<Comanda>();
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}