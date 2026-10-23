using DTOs;

namespace Application.Services
{
    public interface IReporteService
    {
        Task<IEnumerable<VentaPorDiaDTO>> GetVentasPorDiaAsync(DateTime desde, DateTime hasta);
        Task<IEnumerable<ProductoMasVendidoDTO>> GetProductosMasVendidosAsync(DateTime desde, DateTime hasta, int top);
    }
}
