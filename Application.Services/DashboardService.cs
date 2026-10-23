
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using Domain.Model;
using DTOs;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly RestoFlowDbContext _context;

        public DashboardService(RestoFlowDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardResumenDTO> GetResumenDiarioAsync()
        {
            var hoy = DateTime.Today;
            var resumen = new DashboardResumenDTO();

            // 1. Métricas de Mesas
            var todasLasMesas = await _context.Mesas.ToListAsync();
            resumen.MesasTotales = todasLasMesas.Count;

            // Buscamos comandas activas (que no estén pagadas ni canceladas)
            var comandasActivas = await _context.Comandas
                .Include(c => c.Mesa)
                .Where(c => c.Estado != EstadoComanda.Pagada && c.Estado != EstadoComanda.Cancelada)
                .ToListAsync();

            var idsMesasOcupadas = comandasActivas.Select(c => c.MesaId).Distinct().ToHashSet();
            resumen.MesasOcupadas = idsMesasOcupadas.Count;
            resumen.MesasLibres = Math.Max(0, resumen.MesasTotales - resumen.MesasOcupadas);

            // 2. Grilla Rápida: Mesas Activas (el total se mantiene actualizado en cada comanda)
            foreach (var comanda in comandasActivas)
            {
                resumen.MesasActivas.Add(new MesaActivaDTO
                {
                    MesaNumero = comanda.MesaId,
                    Capacidad = comanda.Mesa?.Capacidad ?? 0,
                    EstadoComanda = comanda.Estado.ToString(),
                    TotalActual = comanda.Total
                });
            }

            // 3. Ventas del Día: Suma de comandas cobradas durante la fecha de hoy
            resumen.VentasDelDia = await _context.Comandas
                .Where(c => c.Estado == EstadoComanda.Pagada && c.Fecha.Date == hoy)
                .SumAsync(c => c.Total);

            // 4. Pedidos en Cocina: Detalles o comandas en preparación
            resumen.PedidosEnCocina = await _context.DetallesComandas
                .CountAsync(d => d.Comanda.Estado == EstadoComanda.Abierta
                    && (d.Estado == EstadoDetalleComanda.En_Preparacion || d.Estado == EstadoDetalleComanda.Pendiente));

            // 5. Grilla Rápida: Reservas del Día
            var reservasHoy = await _context.Reservas
                .Where(r => r.Fecha.Date == hoy)
                .OrderBy(r => r.Fecha)
                .ToListAsync();

            resumen.ReservasDelDia = reservasHoy.Select(r => new ReservaHoyDTO
            {
                Id = r.Id,
                Cliente = r.NombreCliente,
                Telefono = r.TelefonoCliente,
                Hora = r.Fecha,
                Estado = r.Estado.ToString()
            }).ToList();

            return resumen;
        }
    }
}
