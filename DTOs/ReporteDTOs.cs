namespace DTOs
{
    // Reporte 1: ventas (comandas cobradas) agrupadas por día
    public class VentaPorDiaDTO
    {
        public DateTime Dia { get; set; }
        public int CantidadComandas { get; set; }
        public decimal Total { get; set; }
        public decimal TicketPromedio { get; set; }
    }

    // Reporte 2: ranking de productos más vendidos
    public class ProductoMasVendidoDTO
    {
        public int Puesto { get; set; }
        public string Producto { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int CantidadVendida { get; set; }
        public decimal TotalFacturado { get; set; }
    }
}
