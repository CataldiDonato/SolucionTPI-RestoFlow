namespace Domain.Model
{
    public class DetalleComanda
    {
        // Clave Compuesta: ComandaId + ProductoId
        public int Cantidad { get; set; }
        public EstadoDetalleComanda Estado { get; set; }

        // Relación con Cocinero (Usuario - Opcional)
        public int? CocineroId { get; set; }
        public Usuario? Cocinero { get; set; }

        // Relación con Comanda
        public int ComandaId { get; set; }
        public Comanda Comanda { get; set; } = null!;

        // Relación con Producto
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
    }
}