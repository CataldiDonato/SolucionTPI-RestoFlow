using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class ComandaRepository : IComandaRepository
    {
        private readonly RestoFlowDbContext _context;

        public ComandaRepository(RestoFlowDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comanda>> GetAllAsync()
        {
            return await _context.Comandas
                .Include(c => c.DetallesComandas)
                .ToListAsync();
        }

        public async Task<Comanda?> GetByIdAsync(int id)
        {
            return await _context.Comandas
                .Include(c => c.DetallesComandas)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Comanda> AddAsync(Comanda comanda)
        {
            _context.Comandas.Add(comanda);
            await _context.SaveChangesAsync();
            return comanda;
        }

        public async Task<bool> UpdateAsync(Comanda comanda)
        {
            var existente = await _context.Comandas.FindAsync(comanda.Id);
            if (existente != null)
            {
                existente.MesaId = comanda.MesaId;
                existente.MozoId = comanda.MozoId;
                existente.Fecha = comanda.Fecha;
                existente.Estado = comanda.Estado;
                existente.MedioDePagoId = comanda.MedioDePagoId;
                existente.Total = comanda.Total;

                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Comandas.FindAsync(id);
            if (existente != null)
            {
                _context.Comandas.Remove(existente);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<DetalleComanda>> GetDetallesByComandaIdAsync(int comandaId)
        {
            return await _context.DetallesComandas
                .Include(d => d.Producto)
                .Where(d => d.ComandaId == comandaId)
                .ToListAsync();
        }

        // Para la cocina: comandas abiertas con sus platos y los datos del producto
        public async Task<IEnumerable<Comanda>> GetAbiertasConProductosAsync()
        {
            return await _context.Comandas
                .Include(c => c.DetallesComandas)
                    .ThenInclude(d => d.Producto)
                .Where(c => c.Estado == EstadoComanda.Abierta)
                .OrderBy(c => c.Fecha)
                .ToListAsync();
        }
    }
}