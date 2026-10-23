using Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
            try
            {
                _context.Mesas.Add(mesa);
                await _context.SaveChangesAsync();
                return mesa;
            }
            catch
            {
                // Limpia la memoria si falla para no trabar futuras operaciones
                _context.ChangeTracker.Clear();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Mesa mesa)
        {
            try
            {
                var existente = await _context.Mesas.FirstOrDefaultAsync(m => m.Id == mesa.Id);
                if (existente == null) return false;

                existente.capacidad(mesa.Capacidad);

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                _context.ChangeTracker.Clear();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var existente = await _context.Mesas
                    .Include(m => m.Comandas)
                    .Include(m => m.Reservas)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (existente == null) return false;

                // REGLA DE NEGOCIO: No se puede borrar una mesa con historial
                if (existente.Comandas.Any() || existente.Reservas.Any())
                {
                    throw new InvalidOperationException("No se puede eliminar la mesa porque tiene comandas o reservas asociadas en el sistema.");
                }

                _context.Mesas.Remove(existente);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                // Limpiamos el rastreador para que la orden de DELETE no quede trabada en memoria
                _context.ChangeTracker.Clear();
                throw;
            }
        }
    }
}
