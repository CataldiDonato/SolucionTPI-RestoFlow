using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class DashboardResumenDTO
    {
        // Métricas de tarjetas (KPIs)
        public int MesasOcupadas { get; set; }
        public int MesasLibres { get; set; }
        public int MesasTotales { get; set; }
        public decimal VentasDelDia { get; set; }
        public int PedidosEnCocina { get; set; }

        // Listas para las grillas rápidas
        public List<MesaActivaDTO> MesasActivas { get; set; } = new();
        public List<ReservaHoyDTO> ReservasDelDia { get; set; } = new();
    }

    public class MesaActivaDTO
    {
        public int MesaNumero { get; set; }
        public int Capacidad { get; set; }
        public string EstadoComanda { get; set; } = string.Empty;
        public decimal TotalActual { get; set; }
    }

    public class ReservaHoyDTO
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public DateTime Hora { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
