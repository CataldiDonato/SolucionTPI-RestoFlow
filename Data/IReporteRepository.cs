using DTOs;

namespace Data
{
    public interface IReporteRepository
    {
        Task<IEnumerable<VentaPorDiaDTO>> GetVentasPorDiaAsync(DateTime desde, DateTime hasta);
        Task<IEnumerable<ProductoMasVendidoDTO>> GetProductosMasVendidosAsync(DateTime desde, DateTime hasta, int top);
    }
}
