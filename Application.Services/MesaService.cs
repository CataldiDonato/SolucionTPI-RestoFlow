using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class MesaService : IMesaService
    {
        private readonly IMesaRepository _mesaRepository;

        public MesaService(IMesaRepository mesaRepository)
        {
            _mesaRepository = mesaRepository;
        }

        public async Task<IEnumerable<MesaDTO>> GetAllAsync()
        {
            var mesas = await _mesaRepository.GetAllAsync();
            return mesas.Select(m => new MesaDTO
            {
                Id = m.Id,
                Capacidad = m.Capacidad
            });
        }

        public async Task<MesaDTO?> GetByIdAsync(int id)
        {
            var mesa = await _mesaRepository.GetByIdAsync(id);  
            if (mesa == null) return null;

            return new MesaDTO
            {
                Id = mesa.Id,
                Capacidad = mesa.Capacidad
            };
        }

        public async Task<MesaDTO> CreateAsync(CrearMesaDTO dto)
        {
            var nuevaMesa = new Mesa(dto.Capacidad);

            var creada = await _mesaRepository.AddAsync(nuevaMesa);

            return new MesaDTO
            { 
                Id = creada.Id,
                Capacidad = creada.Capacidad
            };
        }

        public async Task<bool> UpdateAsync(int id, MesaDTO dto)
        {
            var mesa = await _mesaRepository.GetByIdAsync(id);
            if (mesa == null) return false;
            mesa.capacidad(dto.Capacidad);

            return await _mesaRepository.UpdateAsync(mesa);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _mesaRepository.DeleteAsync(id);
        }
    }
}