namespace Domain.Model
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public TipoProducto Tipo { get; set; }

        // Relación con Categoria
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;       

        // Relaciones
        public ICollection<PrecioProducto> Precios { get; set; } = new List<PrecioProducto>();
        public ICollection<DetalleComanda> DetallesComandas { get; set; } = new List<DetalleComanda>();
    }
}