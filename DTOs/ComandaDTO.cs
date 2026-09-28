using Domain.Model;

namespace DTOs
{
    public class ComandaDTO
    {
        public int Id { get; set; }
        public int IdMesa { get; set; }
        public int IdMozo { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public EstadoComanda Estado { get; set; }      
        public int? IdMedioDePago { get; set; }        
    }

    public class CrearComandaDTO
    {
        public int IdMesa { get; set; }
        public int IdMozo { get; set; }
        public DateTime Fecha { get; set; }

        public List<CrearDetallesComandaDTO> Detalles { get; set; } = new List<CrearDetallesComandaDTO>();
    }

    public class CerrarComandaDTO
    {
        public int IdComanda { get; set; }
        public int IdMedioDePago { get; set; }
    }
}