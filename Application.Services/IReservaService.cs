using DTOs;

namespace Application.Services
{
    public interface IReservaService
    {
        Task<IEnumerable<ReservaDTO>> GetAllAsync();
        Task<ReservaDTO?> GetByIdAsync(int id);
        Task<ReservaDTO> CreateAsync(CrearReservaDTO dto);
        Task<bool> UpdateAsync(int id, ReservaDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}