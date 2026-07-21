using DTOs;

namespace Application.Services
{
    public interface IMesaService
    {
        Task<IEnumerable<MesaDTO>> GetAllAsync();
        Task<MesaDTO?> GetByIdAsync(int id);
        Task<MesaDTO> CreateAsync(CrearMesaDTO dto);
        Task<bool> UpdateAsync(int id, MesaDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}