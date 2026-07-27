namespace Domain.Model
{
    public class Mesa
    {
        public int Id { get; set; }
        public int Capacidad { get; private set; }

        public Mesa(int capacidad)
        {
            if (capacidad < 1)
                throw new ArgumentException("La capacidad debe ser de al menos 1 persona.");

            Capacidad = capacidad;
        }

        public void capacidad(int capacidad)
        {
            Capacidad = capacidad;
        }
        protected Mesa() { }

        // Relaciones
        public ICollection<Comanda> Comandas { get; set; } = new List<Comanda>();
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();   
    }
}