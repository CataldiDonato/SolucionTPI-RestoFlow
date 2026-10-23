using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IComandaServices
    {
        Task<IEnumerable<ComandaDTO>> GetAllAsync();
        Task<ComandaDTO?> GetByIdAsync(int id);
        Task<ComandaDTO> CreateAsync(CrearComandaDTO dto);
        Task<bool> UpdateAsync(int id, ComandaDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> AgregarProductoAComanda(int comandaId, int productoId, int cantidad);
        Task<bool> RecalcularYGuardarTotal(int comandaID);
        Task<bool> CerrarComandaAsync(int comandaId, int medioDePagoId);
        Task<IEnumerable<DetalleComandaDTO>> GetDetallesByComandaIdAsync(int comandaId);
        Task<IEnumerable<ComandaCocinaDTO>> GetComandasCocinaAsync();
        Task<bool> ModificarCantidadAsync(int comandaId, int productoId, int cantidad);
        Task<bool> QuitarProductoAsync(int comandaId, int productoId);
        Task<bool> CancelarComandaAsync(int comandaId);
        Task<IEnumerable<MedioDePagoDTO>> GetMediosDePagoAsync();
    }
}
