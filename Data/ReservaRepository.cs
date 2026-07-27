using Domain.Model;

namespace Data
{
    public class ReservaRepository : IReservaRepository
    {
        private static readonly List<Reserva> _reservas = new();
        private static int _nextId = 1;

        public async Task<IEnumerable<Reserva>> GetAllAsync()
        {
            return _reservas;
        }

        public async Task<Reserva?> GetByIdAsync(int id)
        {
            return _reservas.FirstOrDefault(r => r.Id == id);
        }

        public async Task<Reserva> AddAsync(Reserva reserva)
        {
            reserva.Id = _nextId++;
            _reservas.Add(reserva);
            return reserva;
        }

        public async Task<bool> UpdateAsync(Reserva reserva)
        {
            var existente = _reservas.FirstOrDefault(r => r.Id == reserva.Id);
            if (existente == null) return false;

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = _reservas.FirstOrDefault(r => r.Id == id);
            if (existente == null) return false;

            _reservas.Remove(existente);
            return true;
        }
    }
}