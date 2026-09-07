using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly RestoFlowDbContext _context;

        public ReservaRepository(RestoFlowDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reserva>> GetAllAsync()
        {
            // Cargamos las reservas incluyendo las mesas asociadas (Eager Loading)
            return await _context.Reservas
                .Include(r => r.Mesas)
                .ToListAsync();
        }

        public async Task<Reserva?> GetByIdAsync(int id)
        {
            return await _context.Reservas
                .Include(r => r.Mesas)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Reserva> AddAsync(Reserva reserva)
        {
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            return reserva;
        }

        public async Task<bool> UpdateAsync(Reserva reserva)
        {
            var existente = await _context.Reservas.FirstOrDefaultAsync(r => r.Id == reserva.Id);
            if (existente == null) return false;

            existente.fecha(reserva.Fecha);
            existente.nombreCliente(reserva.NombreCliente);
            existente.telefonoCliente(reserva.TelefonoCliente);
            existente.estado(reserva.Estado);
            existente.cantidadComensales(reserva.CantidadComensales);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelarAsync(Reserva reserva)
        {
            var existente = await _context.Reservas.FirstOrDefaultAsync(r => r.Id == reserva.Id);
            if (existente == null) return false;

            existente.Cancelar(reserva.MotivoCancelacion);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Reservas.FirstOrDefaultAsync(r => r.Id == id);
            if (existente == null) return false;

            _context.Reservas.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}