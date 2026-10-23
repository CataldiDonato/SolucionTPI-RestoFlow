namespace Domain.Model
{
    public class Reserva
    {
        public int Id { get; set; }
        public DateTime Fecha { get; private set;}  
        public string NombreCliente { get; private set; }
        public string TelefonoCliente { get; private set; }

        public EstadoReserva Estado { get; private set; }
        public string? MotivoCancelacion { get; private set; }

        public int CantidadComensales { get; private set; }

        public ICollection<Mesa> Mesas { get; } = new List<Mesa>();

        public Reserva(DateTime fecha, string nombreCliente, string telefonoCliente)
        {
            if (string.IsNullOrWhiteSpace(nombreCliente))
                throw new ArgumentException("El nombre del cliente es obligatorio.");
            if (string.IsNullOrWhiteSpace(telefonoCliente))
                throw new ArgumentException("El teléfono del cliente es obligatorio.");

            Fecha = fecha;
            NombreCliente = nombreCliente;
            TelefonoCliente = telefonoCliente;
            Estado = EstadoReserva.Pendiente; // Estado inicial por defecto
        }

        protected Reserva() { }

        public void Cancelar(string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
                throw new ArgumentException("El motivo de cancelación es obligatorio para cancelar la reserva.");

            if (Estado == EstadoReserva.Cancelada)
                throw new InvalidOperationException("La reserva ya se encuentra cancelada.");

            Estado = EstadoReserva.Cancelada;
            MotivoCancelacion = motivo;
        }
        public void estado(EstadoReserva estado)
        {
            Estado = estado;
        }

        public void Confirmar()
        {
            if (Estado == EstadoReserva.Confirmada)
                throw new InvalidOperationException("La reserva ya se encuentra confirmada.");
            Estado = EstadoReserva.Confirmada;
            MotivoCancelacion = null;
        }
        public void AsignarMesa(Mesa mesa)
        {
            Mesas.Add(mesa);
        }

        public void fecha(DateTime fecha)
        {
            Fecha = fecha;
        }

        public void nombreCliente(string nombre)
        {
            NombreCliente = nombre;
        }

        public void telefonoCliente(string telefono)
        {
            TelefonoCliente = telefono;
        }

        public void cantidadComensales(int cant)
        {
            CantidadComensales = cant;

        }

    }
}