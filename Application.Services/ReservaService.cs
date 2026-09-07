using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly IMesaRepository _mesaRepository; // Inyectamos el repositorio de mesas


        public ReservaService(IReservaRepository reservaRepository, IMesaRepository mesaRepository)
        {
            _reservaRepository = reservaRepository;
            _mesaRepository = mesaRepository;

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
            var mesa = await _mesaRepository.GetByIdAsync(dto.MesaId);
            if (mesa == null) throw new Exception("La mesa seleccionada no existe.");

            var nuevaReserva = new Reserva(dto.Fecha, dto.NombreCliente, dto.TelefonoCliente);

            //  Asignamos físicamente la relación muchos a muchos en EF Core
            nuevaReserva.Mesas.Add(mesa);

            //persistimos en la base de datos la reserva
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
            var existente = await _reservaRepository.GetByIdAsync(id);
            if (existente == null) return false;

            existente.fecha(dto.Fecha);
            existente.nombreCliente(dto.NombreCliente);
            existente.telefonoCliente(dto.TelefonoCliente);
            existente.cantidadComensales(dto.CantidadComensales); // actualizamos la cantidad de comensales


            if (dto.Estado == "Cancelada")
            {
                existente.Cancelar(dto.MotivoCancelacion ?? string.Empty);
            }
            else if (dto.Estado == "Confirmada")
            {
                existente.Confirmar();
            }

            // Actualizar la mesa si cambió
            var mesaAsociadaActual = existente.Mesas.FirstOrDefault();
            if (mesaAsociadaActual == null || mesaAsociadaActual.Id != dto.MesaId)
            {
                existente.Mesas.Clear();
                var nuevaMesa = await _mesaRepository.GetByIdAsync(dto.MesaId);
                if (nuevaMesa != null)
                {
                    existente.Mesas.Add(nuevaMesa);
                }
            }


            return await _reservaRepository.UpdateAsync(existente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _reservaRepository.DeleteAsync(id);
        }
    }
}