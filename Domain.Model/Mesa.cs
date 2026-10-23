namespace Domain.Model
{
    public class Mesa
    {
        public int Id { get; set; }
        public int Capacidad { get; private set; }

        public Mesa(int capacidad)
        {
            if (capacidad < 1 || capacidad > 20)
                throw new ArgumentException("La capacidad de la mesa debe estar entre 1 y 20 personas.");

            Capacidad = capacidad;
        }

        public void capacidad(int capacidad)
        {
            if (capacidad < 1 || capacidad > 20)
                throw new ArgumentException("La capacidad de la mesa debe estar entre 1 y 20 personas.");
            Capacidad = capacidad;
        }
        protected Mesa() { }

        // Relaciones
        public ICollection<Comanda> Comandas { get; set; } = new List<Comanda>();
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();   
    }
}