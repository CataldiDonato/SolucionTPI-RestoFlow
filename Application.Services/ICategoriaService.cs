using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDTO>> GetAllAsync();
        Task<CategoriaDTO?> GetByIdAsync(int id);
        Task<CategoriaDTO> CreateAsync(CrearCategoriaDTO dto);
        Task<bool> UpdateAsync(int id, CategoriaDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}