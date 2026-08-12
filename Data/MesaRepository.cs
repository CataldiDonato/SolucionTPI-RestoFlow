using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class MesaRepository : IMesaRepository
    {
        private readonly RestoFlowDbContext _context;

        public MesaRepository(RestoFlowDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Mesa>> GetAllAsync()
        {
            return await _context.Mesas.ToListAsync();
        }

        public async Task<Mesa?> GetByIdAsync(int id)
        {
            return await _context.Mesas.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Mesa> AddAsync(Mesa mesa)
        {
            _context.Mesas.Add(mesa);
            await _context.SaveChangesAsync();
            return mesa;
        }

        public async Task<bool> UpdateAsync(Mesa mesa)
        {
            var existente = await _context.Mesas.FirstOrDefaultAsync(m => m.Id == mesa.Id);
            if (existente == null) return false;

            existente.capacidad(mesa.Capacidad);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Mesas.FirstOrDefaultAsync(m => m.Id == id);
            if (existente == null) return false;

            _context.Mesas.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}