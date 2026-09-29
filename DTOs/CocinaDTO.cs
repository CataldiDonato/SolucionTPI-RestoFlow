using Domain.Model;

namespace DTOs
{
    // Comanda vista desde la cocina: cabecera + los platos con su estado
    public class ComandaCocinaDTO
    {
        public int Id { get; set; }
        public int IdMesa { get; set; }
        public DateTime Fecha { get; set; }
        public List<DetalleCocinaDTO> Detalles { get; set; } = new List<DetalleCocinaDTO>();
    }

    public class DetalleCocinaDTO
    {
        public int IdComanda { get; set; }
        public int IdProducto { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public string ProductoDescripcion { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public EstadoDetalleComanda Estado { get; set; }
        public int? IdCocinero { get; set; }
    }
}
