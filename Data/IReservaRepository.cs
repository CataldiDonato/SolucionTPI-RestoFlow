using Domain.Model;

namespace Data
{
    public interface IReservaRepository
    {
        Task<IEnumerable<Reserva>> GetAllAsync();
        Task<Reserva?> GetByIdAsync(int id);
        Task<Reserva> AddAsync(Reserva reserva);
        Task<bool> UpdateAsync(Reserva reserva);
        Task<bool> DeleteAsync(int id);
    }
}