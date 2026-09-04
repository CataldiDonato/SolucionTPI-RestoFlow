using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class DetalleComandaRepository : IDetalleComandaRepository
    {
        private readonly RestoFlowDbContext _context;

        public DetalleComandaRepository(RestoFlowDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DetalleComanda>> GetAllAsync()
        {
            return await _context.DetallesComandas.ToListAsync();
        }

        public async Task<DetalleComanda?> GetByIdAsync(int comandaId, int productoId)
        {
            return await _context.DetallesComandas.FindAsync(comandaId, productoId);
        }

        public async Task<DetalleComanda> AddAsync(DetalleComanda detalleComanda)
        {
            _context.DetallesComandas.Add(detalleComanda);
            await _context.SaveChangesAsync();
            return detalleComanda;
        }

        public async Task<bool> UpdateAsync(DetalleComanda detalleComanda)
        {
            var existente = await _context.DetallesComandas.FindAsync(detalleComanda.ComandaId, detalleComanda.ProductoId);
            if (existente != null)
            {
                existente.Cantidad = detalleComanda.Cantidad;
                existente.Estado = detalleComanda.Estado;
                existente.SubTotal = detalleComanda.SubTotal;
                existente.CocineroId = detalleComanda.CocineroId;

                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteAsync(int comandaId, int productoId)
        {
            var existente = await _context.DetallesComandas.FindAsync(comandaId, productoId);
            if (existente != null)
            {
                _context.DetallesComandas.Remove(existente);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}