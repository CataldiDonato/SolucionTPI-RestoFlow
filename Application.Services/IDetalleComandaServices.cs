using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using Application.Services;

namespace Application.Services
{
    internal interface IDetalleComandaServices
    {
        Task<IEnumerable<DetalleComandaDTO>> GetAllAsync();
        Task<DetalleComandaDTO?> GetByIdAsync(int comandaId, int productoID);
        Task<bool> CreateAsync(CrearDetallesComandaDTO dto);
        Task<bool> UpdateAsync(int comandaId, int productoID, DetalleComandaDTO dto);
        Task<bool> DeleteAsync(int comandaId, int productoID);


    }
}
