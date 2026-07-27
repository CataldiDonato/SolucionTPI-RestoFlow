using Domain.Model;

namespace Data
{   
    public class MesaRepository : IMesaRepository
    {
        
        private static readonly List<Mesa> _mesas = new()
        {
            new Mesa(4) {Id=1},
            new Mesa(6) {Id=2},
            new Mesa(2) {Id=3},

        };
        private static int _nextId = 4;

        public async Task<IEnumerable<Mesa>> GetAllAsync()
        {
            return _mesas;
        }

        public async Task<Mesa?> GetByIdAsync(int id)
        {
            return _mesas.FirstOrDefault(m => m.Id == id);
        }

        public async Task<Mesa> AddAsync(Mesa mesa)
        {
            mesa.Id = _nextId++;
            _mesas.Add(mesa);
            return mesa;
        }

        public async Task<bool> UpdateAsync(Mesa mesa)
        {
            var existente = _mesas.FirstOrDefault(m => m.Id == mesa.Id);
            if (existente == null) return false;

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = _mesas.FirstOrDefault(m => m.Id == id);
            if (existente == null) return false;

            _mesas.Remove(existente);
            return true;
        }
    }
}