namespace Domain.Model
{
    public class Comanda
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public EstadoComanda Estado { get; set; } = EstadoComanda.Abierta;

        // Relación con Mesa
        public int MesaId { get; set; }
        public Mesa Mesa { get; set; } = null!;

        // Relación con Mozo (Usuario)
        public int MozoId { get; set; }
        public Usuario Mozo { get; set; } = null!;

        // Relación con Medio de Pago (Opcional)
        public int? MedioDePagoId { get; set; }
        public MedioDePago? MedioDePago { get; set; }

        // Relación con Detalle Comanda
        public ICollection<DetalleComanda> DetallesComandas { get; set; } = new List<DetalleComanda>();
    }
}