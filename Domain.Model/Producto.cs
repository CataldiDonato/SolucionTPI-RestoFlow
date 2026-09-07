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
        //  public ICollection<PrecioProducto> Precios { get; set; } = new List<PrecioProducto>();

        public List<PrecioProducto> Precios { get; set; } = new List<PrecioProducto>();
        public ICollection<DetalleComanda> DetallesComandas { get; set; } = new List<DetalleComanda>();
        public float PrecioInicial { get; set; }

        public void descripcion(string desc)
        {
            Descripcion = desc;
        }
        public void nombre(string nombre)
        {
            Nombre = nombre;
        }
        public void tipo(TipoProducto tipo)
        {
            Tipo = tipo;
        }
        public void categoria(Categoria categoria)
        {
            Categoria = categoria;
            CategoriaId = categoria.Id;
        }

        public void precio(PrecioProducto nuevoPrecio)
        {
            //busco el índice del precio existente
          int indice = Precios.FindIndex(p => p.FechaDesde == nuevoPrecio.FechaDesde && p.ProductoId == nuevoPrecio.ProductoId);

            if (indice != -1)
            {

                // Si existe, se reemplaza el objeto en esa posición exacta
                Precios[indice] = nuevoPrecio;
            }
            else
            {
                // Si no existía (ej. precio inicial o nuevo registro histórico), se agrega al final de la lista
                Precios.Add(nuevoPrecio);
            }
        }
    }
}