using Domain.Model;

namespace Data
{
    public interface IComandaRepository
    {
        Task<IEnumerable<Comanda>> GetAllAsync();
        Task<Comanda?> GetByIdAsync(int id);
        Task<Comanda> AddAsync(Comanda comanda);
        Task<bool> UpdateAsync(Comanda comanda);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<DetalleComanda>> GetDetallesByComandaIdAsync(int comandaId);
        Task<IEnumerable<Comanda>> GetAbiertasConProductosAsync();
        Task<IEnumerable<MedioDePago>> GetMediosDePagoAsync();
        Task<bool> MesaTieneComandaAbiertaAsync(int mesaId, int? excluirComandaId = null);
    }
}