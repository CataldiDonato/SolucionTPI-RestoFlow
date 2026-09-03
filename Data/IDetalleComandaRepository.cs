using Domain.Model;

namespace Data
{
    public interface IDetalleComandaRepository
    {
        Task<IEnumerable<DetalleComanda>> GetAllAsync();
        Task<DetalleComanda?> GetByIdAsync(int comandaId, int productoId);
        Task<DetalleComanda> AddAsync(DetalleComanda detalleComanda);
        Task<bool> UpdateAsync(DetalleComanda detalleComanda);
        Task<bool> DeleteAsync(int comandaId, int productoId);
    }
}