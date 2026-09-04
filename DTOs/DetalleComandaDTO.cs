using Domain.Model;

namespace DTOs
{
    public class DetalleComandaDTO
    {
        public int IdComanda { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }
        public EstadoDetalleComanda Estado { get; set; } 
        public int? IdCocinero { get; set; }             
    }

    public class CrearDetallesComandaDTO
    {
        public int IdComanda { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
    }

    public class CambiarEstadoDetalleDTO
    {
        public int IdComanda { get; set; }
        public int IdProducto { get; set; }
        public EstadoDetalleComanda NuevoEstado { get; set; }
        public int? IdCocinero { get; set; } // Requerido al pasar a 'En_Preparacion'
    }
}