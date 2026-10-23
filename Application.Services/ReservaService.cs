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
            // Obtenemos todas las reservas desde la base de datos
            var reservasDb = await _reservaRepository.GetAllAsync();

            // Eliminamos duplicados en memoria usando el ID (por si el JOIN multiplicó filas)
            var reservasUnicas = reservasDb
                .GroupBy(r => r.Id)
                .Select(g => g.First())
                .ToList();

            var listaDTOs = new List<ReservaDTO>();

            foreach (var r in reservasUnicas)
            {
                // Buscamos si tiene alguna mesa asociada
                var mesaAsociada = r.Mesas?.FirstOrDefault();
                int idMesa = mesaAsociada != null ? mesaAsociada.Id : 0;

                listaDTOs.Add(new ReservaDTO
                {
                    Id = r.Id,
                    Fecha = r.Fecha,
                    NombreCliente = r.NombreCliente,
                    TelefonoCliente = r.TelefonoCliente,
                    Estado = r.Estado.ToString(),
                    MotivoCancelacion = r.MotivoCancelacion,
                    CantidadComensales = r.CantidadComensales, // Debería funcionar si la tabla tiene los datos 
                    MesaId = idMesa // Asignación segura
                });
            }

            return listaDTOs;
        }

        public async Task<ReservaDTO?> GetByIdAsync(int id)
        {
            var r = await _reservaRepository.GetByIdAsync(id);
            if (r == null) return null;

            var mesaAsociada = r.Mesas?.FirstOrDefault();
            int idMesa = mesaAsociada != null ? mesaAsociada.Id : 0; //(agregue estas dos lineas)

            return new ReservaDTO
            {
                Id = r.Id,
                Fecha = r.Fecha,
                NombreCliente = r.NombreCliente,
                TelefonoCliente = r.TelefonoCliente,
                Estado = r.Estado.ToString(),
                MotivoCancelacion = r.MotivoCancelacion,

                CantidadComensales = r.CantidadComensales, //(agregue estas dos lineas)
                MesaId = idMesa

            };
        }

        public async Task<ReservaDTO> CreateAsync(CrearReservaDTO dto)
        {
            var mesa = await _mesaRepository.GetByIdAsync(dto.MesaId);
            if (mesa == null) throw new ArgumentException("La mesa seleccionada no existe.");
            if (dto.Fecha < DateTime.Now.AddMinutes(-5))
                throw new ArgumentException("La fecha de la reserva no puede estar en el pasado.");
            ValidarComensales(dto.CantidadComensales, mesa);

            var nuevaReserva = new Reserva(dto.Fecha, dto.NombreCliente, dto.TelefonoCliente);

            // ¡ESTA ES LA LÍNEA QUE FALTABA! 
            // Le pasamos los comensales del formulario a la entidad antes de guardar
            nuevaReserva.cantidadComensales(dto.CantidadComensales);

            // Asignamos físicamente la relación muchos a muchos en EF Core
            nuevaReserva.Mesas.Add(mesa);

            // Persistimos en la base de datos la reserva
            var creada = await _reservaRepository.AddAsync(nuevaReserva);

            return new ReservaDTO
            {
                Id = creada.Id,
                Fecha = creada.Fecha,
                NombreCliente = creada.NombreCliente,
                TelefonoCliente = creada.TelefonoCliente,
                Estado = creada.Estado.ToString(),
                MotivoCancelacion = creada.MotivoCancelacion,

                // AGREGAMOS ESTAS DOS PARA QUE EL DTO VUELVA COMPLETO
                CantidadComensales = creada.CantidadComensales,
                MesaId = dto.MesaId
            };
        }

        public async Task<bool> UpdateAsync(int id, ReservaDTO dto)
        {
            var existente = await _reservaRepository.GetByIdAsync(id);
            if (existente == null) return false;

            var mesaElegida = await _mesaRepository.GetByIdAsync(dto.MesaId);
            if (mesaElegida == null) throw new ArgumentException("La mesa seleccionada no existe.");
            ValidarComensales(dto.CantidadComensales, mesaElegida);

            existente.fecha(dto.Fecha);
            existente.nombreCliente(dto.NombreCliente);
            existente.telefonoCliente(dto.TelefonoCliente);
            existente.cantidadComensales(dto.CantidadComensales); // actualizamos la cantidad de comensales


            // Solo se dispara la transición si el estado cambió (si no, el dominio avisa "ya está confirmada")
            if (dto.Estado == "Cancelada" && existente.Estado != EstadoReserva.Cancelada)
            {
                existente.Cancelar(dto.MotivoCancelacion ?? string.Empty);
            }
            else if (dto.Estado == "Confirmada" && existente.Estado != EstadoReserva.Confirmada)
            {
                existente.Confirmar();
            }
            else if (dto.Estado == "Pendiente" && existente.Estado != EstadoReserva.Pendiente)
            {
                existente.estado(EstadoReserva.Pendiente);
            }

            // Actualizar la mesa si cambió
            var mesaAsociadaActual = existente.Mesas.FirstOrDefault();
            if (mesaAsociadaActual == null || mesaAsociadaActual.Id != dto.MesaId)
            {
                existente.Mesas.Clear();
                existente.Mesas.Add(mesaElegida);
            }


            return await _reservaRepository.UpdateAsync(existente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _reservaRepository.DeleteAsync(id);
        }
    
        private static void ValidarComensales(int comensales, Mesa mesa)
        {
            if (comensales < 1)
                throw new ArgumentException("La cantidad de comensales debe ser al menos 1.");
            if (comensales > mesa.Capacidad)
                throw new InvalidOperationException($"La mesa {mesa.Id} tiene capacidad para {mesa.Capacidad} personas y la reserva es para {comensales}.");
        }
    }
}
