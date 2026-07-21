using Domain.Model;

namespace Data
{
    public class MesaRepository : IMesaRepository
    {
        
        private static readonly List<Mesa> _mesas = new()
        {
            new Mesa { Id = 1, Capacidad = 2 },
            new Mesa { Id = 2, Capacidad = 4 },
            new Mesa { Id = 3, Capacidad = 6 }
        };
        private static int _nextId = 4;

        public async Task<IEnumerable<Mesa>> GetAllAsync()
        {
            await Task.Delay(5); // Simula latencia
            return _mesas;
        }

        public async Task<Mesa?> GetByIdAsync(int id)
        {
            await Task.Delay(5);
            return _mesas.FirstOrDefault(m => m.Id == id);
        }

        public async Task<Mesa> AddAsync(Mesa mesa)
        {
            await Task.Delay(5);
            mesa.Id = _nextId++;
            _mesas.Add(mesa);
            return mesa;
        }

        public async Task<bool> UpdateAsync(Mesa mesa)
        {
            await Task.Delay(5);
            var existente = _mesas.FirstOrDefault(m => m.Id == mesa.Id);
            if (existente == null) return false;

            existente.Capacidad = mesa.Capacidad;
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await Task.Delay(5);
            var existente = _mesas.FirstOrDefault(m => m.Id == id);
            if (existente == null) return false;

            _mesas.Remove(existente);
            return true;
        }
    }
}