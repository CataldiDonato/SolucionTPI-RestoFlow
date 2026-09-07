using Data;
using Domain.Model;
using DTOs;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Application.Services
{
    public class ComandaServices : IComandaServices
    {
        public readonly IComandaRepository _comandaRepository;
        public readonly IDetalleComandaServices _detalleComandaServices;

        public ComandaServices(IComandaRepository comandaRepository, IDetalleComandaServices detalleComandaServices)
        {
            _comandaRepository = comandaRepository;
            _detalleComandaServices = detalleComandaServices;
        }

        public async Task<IEnumerable<ComandaDTO>> GetAllAsync()
        {
            var comandas = await _comandaRepository.GetAllAsync();
            return comandas.Select(c => new ComandaDTO
            {
                Id = c.Id,
                IdMesa = c.MesaId,
                IdMozo = c.MozoId,
                Estado = c.Estado,
                Fecha = c.Fecha,
                Total = c.Total
            });
        }

        public async Task<ComandaDTO?> GetByIdAsync(int id)
        {
            var comanda = await _comandaRepository.GetByIdAsync(id);
            if (comanda == null) return null;

            return new ComandaDTO
            {
                Id = comanda.Id,
                IdMesa = comanda.MesaId,
                IdMozo = comanda.MozoId,
                Estado = comanda.Estado, 
                Fecha = comanda.Fecha,
                Total = comanda.Total
            };
        }

        public async Task<ComandaDTO> CreateAsync(CrearComandaDTO dto)
        {
            var nuevaComanda = new Comanda
            {
                MesaId = dto.IdMesa,
                MozoId = dto.IdMozo,
                Fecha = dto.Fecha,
                Total = 0 // Inicializa en 0
            };

            var comanda = await _comandaRepository.AddAsync(nuevaComanda);

            return new ComandaDTO
            {
                Id = comanda.Id,
                IdMesa = comanda.MesaId,
                IdMozo = comanda.MozoId,
                Fecha = comanda.Fecha,
                Total = comanda.Total
            };
        }

        public async Task<bool> UpdateAsync(int id, ComandaDTO dto)
        {
            var comanda = await _comandaRepository.GetByIdAsync(id);
            if (comanda != null)
            {
                comanda.MesaId = dto.IdMesa;
                comanda.MozoId = dto.IdMozo;
                comanda.Fecha = dto.Fecha;
                comanda.Total = dto.Total;

                return await _comandaRepository.UpdateAsync(comanda);
            }
            return false;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _comandaRepository.DeleteAsync(id);
        }

        public async Task<bool> AgregarProductoAComanda(int comandaId, int productoId, int cantidad)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda == null) return false;

            var dto = new CrearDetallesComandaDTO
            {
                IdComanda = comandaId,
                IdProducto = productoId,
                Cantidad = cantidad
            };

            var creado = await _detalleComandaServices.CreateAsync(dto);

            if (creado)
            {
                // Al agregar exitosamente un ítem, recalculamos y guardamos el Total de la Comanda
                await RecalcularYGuardarTotal(comandaId);
                return true;
            }

            return false;
        }

        public async Task<bool> RecalcularYGuardarTotal(int comandaId)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda != null)
            {
                var detalles = await _detalleComandaServices.GetAllAsync();
                var totalCalculado = detalles.Where(d => d.IdComanda == comandaId).Sum(d => d.SubTotal);

                comanda.Total = totalCalculado;
                return await _comandaRepository.UpdateAsync(comanda);
            }
            return false;
        }

        public async Task<bool> CerrarComandaAsync(int comandaId, int medioDePagoId)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);

            // Solo se pueden cerrar comandas existentes y que estén Abiertas
            if (comanda == null || comanda.Estado != EstadoComanda.Abierta)
            {
                return false;
            }

            // Recalculamos el total por seguridad antes de cerrar
            await RecalcularYGuardarTotal(comandaId);

            // Asignamos el medio de pago y cambiamos el estado a Pagada
            comanda.MedioDePagoId = medioDePagoId;
            comanda.Estado = EstadoComanda.Pagada;

            return await _comandaRepository.UpdateAsync(comanda);
        }

        public async Task<IEnumerable<DetalleComandaDTO>> GetDetallesByComandaIdAsync(int comandaId)
        {
            var detalles = await _comandaRepository.GetDetallesByComandaIdAsync(comandaId);

            return detalles.Select(d => new DetalleComandaDTO
            {
                IdComanda = d.ComandaId,
                IdProducto = d.ProductoId,
                Cantidad = d.Cantidad,
                SubTotal = d.SubTotal,
                Estado = d.Estado,
                IdCocinero = d.CocineroId 
            });
        }
    }
}
