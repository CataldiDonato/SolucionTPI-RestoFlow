using DTOs;

namespace Application.Services
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDTO>> GetAllAsync();
        Task<UsuarioDTO?> GetByIdAsync(int id);
        Task<UsuarioDTO> CreateAsync(CrearUsuarioDTO dto);
        Task<bool> UpdateAsync(int id, UsuarioDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<UsuarioDTO?> LoginAsync(LoginRequestDTO dto);
    }
}