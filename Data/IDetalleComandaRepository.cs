using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DTOs;

namespace Data
{
    public interface IDetalleComandaRepository
    {
        Task<IEnumerable<DetalleComanda>> GetAllAsync();
        Task<DetalleComanda?> GetByIdAsync(int Comandaid, int ProductoID);
        Task<DetalleComanda> AddAsync(CrearDetallesComandaDTO dto);
        Task<bool> UpdateAsync(DetalleComanda detalleComanda);
        Task<bool> DeleteAsync(int Comandaid, int ProductoID);
    }
}
