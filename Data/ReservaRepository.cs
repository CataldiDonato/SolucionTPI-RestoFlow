using Domain.Model;

namespace Data
{
    public class ReservaRepository : IReservaRepository
    {
        private static readonly List<Reserva> _reservas = new();
        private static int _nextId = 1;

        public async Task<IEnumerable<Reserva>> GetAllAsync()
        {
            await Task.Delay(5);
            return _reservas;
        }

        public async Task<Reserva?> GetByIdAsync(int id)
        {
            await Task.Delay(5);
            return _reservas.FirstOrDefault(r => r.Id == id);
        }

        public async Task<Reserva> AddAsync(Reserva reserva)
        {
            await Task.Delay(5);
            reserva.Id = _nextId++;
            _reservas.Add(reserva);
            return reserva;
        }

        public async Task<bool> UpdateAsync(Reserva reserva)
        {
            await Task.Delay(5);
            var existente = _reservas.FirstOrDefault(r => r.Id == reserva.Id);
            if (existente == null) return false;

            existente.Fecha = reserva.Fecha;
            existente.NombreCliente = reserva.NombreCliente;
            existente.TelefonoCliente = reserva.TelefonoCliente;
            existente.Estado = reserva.Estado;
            existente.MotivoCancelacion = reserva.MotivoCancelacion;
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await Task.Delay(5);
            var existente = _reservas.FirstOrDefault(r => r.Id == id);
            if (existente == null) return false;

            _reservas.Remove(existente);
            return true;
        }
    }
}