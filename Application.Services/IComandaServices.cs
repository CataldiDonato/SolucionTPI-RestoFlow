using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    internal interface IComandaServices
    {
        Task<IEnumerable<ComandaDTO>> GetAllAsync();
        Task<ComandaDTO?> GetByIdAsync(int id);
        Task<ComandaDTO> CreateAsync(CrearComandaDTO dto);
        Task<bool> UpdateAsync(int id, ComandaDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
