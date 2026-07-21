using Domain.Model;

namespace Data
{
    public interface IMesaRepository
    {
        Task<IEnumerable<Mesa>> GetAllAsync();
        Task<Mesa?> GetByIdAsync(int id);
        Task<Mesa> AddAsync(Mesa mesa);
        Task<bool> UpdateAsync(Mesa mesa);
        Task<bool> DeleteAsync(int id);
    }
}