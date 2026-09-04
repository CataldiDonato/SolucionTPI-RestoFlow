using Application.Services;
using Domain.Model;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IDetalleComandaServices
    {
        Task<IEnumerable<DetalleComandaDTO>> GetAllAsync();
        Task<DetalleComandaDTO?> GetByIdAsync(int comandaId, int productoId);
        Task<bool> CreateAsync(CrearDetallesComandaDTO dto);
        Task<bool> UpdateAsync(int comandaId, int productoId, DetalleComandaDTO dto);
        Task<bool> DeleteAsync(int comandaId, int productoId);
        Task<bool> CambiarEstadoPlatoAsync(int comandaId, int productoId, EstadoDetalleComanda nuevoEstado, int? cocineroId = null);
    }
}


