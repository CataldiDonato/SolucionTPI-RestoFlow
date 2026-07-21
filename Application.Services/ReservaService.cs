using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _reservaRepository;

        public ReservaService(IReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository;
        }

        public async Task<IEnumerable<ReservaDTO>> GetAllAsync()
        {
            var reservas = await _reservaRepository.GetAllAsync();
            return reservas.Select(r => new ReservaDTO
            {
                Id = r.Id,
                Fecha = r.Fecha,
                NombreCliente = r.NombreCliente,
                TelefonoCliente = r.TelefonoCliente,
                Estado = r.Estado.ToString(),
                MotivoCancelacion = r.MotivoCancelacion
            });
        }

        public async Task<ReservaDTO?> GetByIdAsync(int id)
        {
            var r = await _reservaRepository.GetByIdAsync(id);
            if (r == null) return null;

            return new ReservaDTO
            {
                Id = r.Id,
                Fecha = r.Fecha,
                NombreCliente = r.NombreCliente,
                TelefonoCliente = r.TelefonoCliente,
                Estado = r.Estado.ToString(),
                MotivoCancelacion = r.MotivoCancelacion
            };
        }

        public async Task<ReservaDTO> CreateAsync(CrearReservaDTO dto)
        {
            var nuevaReserva = new Reserva
            {
                Fecha = dto.Fecha,
                NombreCliente = dto.NombreCliente,
                TelefonoCliente = dto.TelefonoCliente,
                Estado = EstadoReserva.Confirmada // Estado por defecto
            };

            var creada = await _reservaRepository.AddAsync(nuevaReserva);

            return new ReservaDTO
            {
                Id = creada.Id,
                Fecha = creada.Fecha,
                NombreCliente = creada.NombreCliente,
                TelefonoCliente = creada.TelefonoCliente,
                Estado = creada.Estado.ToString(),
                MotivoCancelacion = creada.MotivoCancelacion
            };
        }

        public async Task<bool> UpdateAsync(int id, ReservaDTO dto)
        {
            // Intentar parsear el string del DTO de vuelta al Enum de dominio
            if (!Enum.TryParse<EstadoReserva>(dto.Estado, true, out var estadoEnum))
            {
                estadoEnum = EstadoReserva.Confirmada;
            }

            var reserva = new Reserva
            {
                Id = id,
                Fecha = dto.Fecha,
                NombreCliente = dto.NombreCliente,
                TelefonoCliente = dto.TelefonoCliente,
                Estado = estadoEnum,
                MotivoCancelacion = dto.MotivoCancelacion
            };

            return await _reservaRepository.UpdateAsync(reserva);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _reservaRepository.DeleteAsync(id);
        }
    }
}