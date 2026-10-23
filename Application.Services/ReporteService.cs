using Data;
using DTOs;

namespace Application.Services
{
    public class ReporteService : IReporteService
    {
        private readonly IReporteRepository _reporteRepository;

        public ReporteService(IReporteRepository reporteRepository)
        {
            _reporteRepository = reporteRepository;
        }

        public async Task<IEnumerable<VentaPorDiaDTO>> GetVentasPorDiaAsync(DateTime desde, DateTime hasta)
        {
            ValidarRango(desde, hasta);
            return await _reporteRepository.GetVentasPorDiaAsync(desde, hasta);
        }

        public async Task<IEnumerable<ProductoMasVendidoDTO>> GetProductosMasVendidosAsync(DateTime desde, DateTime hasta, int top)
        {
            ValidarRango(desde, hasta);
            if (top < 1 || top > 100)
                throw new ArgumentException("La cantidad de productos del ranking debe estar entre 1 y 100.");

            return await _reporteRepository.GetProductosMasVendidosAsync(desde, hasta, top);
        }

        private static void ValidarRango(DateTime desde, DateTime hasta)
        {
            if (desde.Date > hasta.Date)
                throw new ArgumentException("La fecha 'desde' no puede ser posterior a la fecha 'hasta'.");
            if ((hasta.Date - desde.Date).TotalDays > 366)
                throw new ArgumentException("El rango de fechas no puede superar un año.");
        }
    }
}
