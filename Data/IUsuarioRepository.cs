using Domain.Model;

namespace Data
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario> AddAsync(Usuario reserva);
        Task<bool> UpdateAsync(Usuario reserva);
        Task<bool> DeleteAsync(int id);
        Task<Usuario?> GetByEmailAsync(string email);
        Task<bool> TieneMovimientosAsync(int id);
    }
}