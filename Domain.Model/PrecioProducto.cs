namespace Domain.Model
{
    public class PrecioProducto
    {
        // Clave Compuesta: ProductoId + FechaDesde
        public DateTime FechaDesde { get; set; } = DateTime.Now;
        public decimal Precio { get; set; }

        // Relación con Producto
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
    }
}