namespace Domain.Model
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        // Relaciones
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}