namespace Domain.Model
{
    public class DetalleComanda
    {
        public int Cantidad { get; set; }
        public EstadoDetalleComanda Estado { get; set; } = EstadoDetalleComanda.Pendiente;

        // SubTotal congelado al momento del pedido para preservar el historial de precios
        public decimal SubTotal { get; set; }

        // Relación con Cocinero (Usuario - Opcional)
        public int? CocineroId { get; set; }
        public Usuario? Cocinero { get; set; }

        // Clave Compuesta: ComandaId + ProductoId
        public int ComandaId { get; set; }
        public Comanda Comanda { get; set; } = null!;

        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
    }
}