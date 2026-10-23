using Data;
using Domain.Model;
using DTOs;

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

        private static ComandaDTO MapToDTO(Comanda c) => new ComandaDTO
        {
            Id = c.Id,
            IdMesa = c.MesaId,
            IdMozo = c.MozoId,
            Estado = c.Estado,
            Fecha = c.Fecha,
            Total = c.Total,
            IdMedioDePago = c.MedioDePagoId,
            MozoNombre = c.Mozo?.Nombre ?? string.Empty,
            MedioDePago = c.MedioDePago?.Tipo.ToString() ?? string.Empty,
            CantidadItems = c.DetallesComandas?.Sum(d => d.Cantidad) ?? 0
        };

        public async Task<IEnumerable<ComandaDTO>> GetAllAsync()
        {
            var comandas = await _comandaRepository.GetAllAsync();
            return comandas.Select(MapToDTO);
        }

        public async Task<ComandaDTO?> GetByIdAsync(int id)
        {
            var comanda = await _comandaRepository.GetByIdAsync(id);
            return comanda == null ? null : MapToDTO(comanda);
        }

        // Alta del maestro + sus detalles en una sola operación
        public async Task<ComandaDTO> CreateAsync(CrearComandaDTO dto)
        {
            if (dto.Detalles == null || !dto.Detalles.Any())
                throw new ArgumentException("La comanda debe tener al menos un producto.");
            if (dto.Detalles.Any(d => d.Cantidad < 1 || d.Cantidad > 50))
                throw new ArgumentException("La cantidad de cada producto debe estar entre 1 y 50.");
            if (await _comandaRepository.MesaTieneComandaAbiertaAsync(dto.IdMesa))
                throw new InvalidOperationException($"La mesa {dto.IdMesa} ya tiene una comanda abierta. Agregá los productos a esa comanda.");

            var nuevaComanda = new Comanda
            {
                MesaId = dto.IdMesa,
                MozoId = dto.IdMozo,
                Fecha = DateTime.Now, // la fecha la pone el sistema, no el cliente
                Total = 0
            };

            var comanda = await _comandaRepository.AddAsync(nuevaComanda);

            // Guardamos las líneas de productos (detalles); cada una recalcula el total
            foreach (var detalle in dto.Detalles)
            {
                await AgregarProductoAComanda(comanda.Id, detalle.IdProducto, detalle.Cantidad);
            }

            var comandaActualizada = await _comandaRepository.GetByIdAsync(comanda.Id);
            return MapToDTO(comandaActualizada!);
        }

        // Modificación del maestro: solo se puede cambiar la mesa de una comanda abierta
        public async Task<bool> UpdateAsync(int id, ComandaDTO dto)
        {
            var comanda = await _comandaRepository.GetByIdAsync(id);
            if (comanda == null) return false;

            ValidarAbierta(comanda);
            if (comanda.MesaId != dto.IdMesa && await _comandaRepository.MesaTieneComandaAbiertaAsync(dto.IdMesa, id))
                throw new InvalidOperationException($"La mesa {dto.IdMesa} ya tiene una comanda abierta.");

            comanda.MesaId = dto.IdMesa;
            return await _comandaRepository.UpdateAsync(comanda);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var comanda = await _comandaRepository.GetByIdAsync(id);
            if (comanda == null) return false;

            if (comanda.Estado == EstadoComanda.Pagada)
                throw new InvalidOperationException("No se puede eliminar una comanda cobrada: forma parte del historial de ventas.");

            return await _comandaRepository.DeleteAsync(id);
        }

        public async Task<bool> AgregarProductoAComanda(int comandaId, int productoId, int cantidad)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda == null) return false;

            ValidarAbierta(comanda);
            if (cantidad < 1 || cantidad > 50)
                throw new ArgumentException("La cantidad debe estar entre 1 y 50.");

            var creado = await _detalleComandaServices.CreateAsync(new CrearDetallesComandaDTO
            {
                IdComanda = comandaId,
                IdProducto = productoId,
                Cantidad = cantidad
            });

            if (creado)
            {
                await RecalcularYGuardarTotal(comandaId);
                return true;
            }

            return false;
        }

        public async Task<bool> ModificarCantidadAsync(int comandaId, int productoId, int cantidad)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda == null) return false;
            ValidarAbierta(comanda);

            if (cantidad < 1 || cantidad > 50)
                throw new ArgumentException("La cantidad debe estar entre 1 y 50.");

            var detalle = await _detalleComandaServices.GetByIdAsync(comandaId, productoId);
            if (detalle == null) return false;
            if (detalle.Estado != EstadoDetalleComanda.Pendiente)
                throw new InvalidOperationException("Ese plato ya está en cocina; no se puede modificar su cantidad.");

            detalle.Cantidad = cantidad;
            var actualizado = await _detalleComandaServices.UpdateAsync(comandaId, productoId, detalle);
            if (actualizado) await RecalcularYGuardarTotal(comandaId);
            return actualizado;
        }

        public async Task<bool> QuitarProductoAsync(int comandaId, int productoId)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda == null) return false;
            ValidarAbierta(comanda);

            var detalle = await _detalleComandaServices.GetByIdAsync(comandaId, productoId);
            if (detalle == null) return false;
            if (detalle.Estado != EstadoDetalleComanda.Pendiente)
                throw new InvalidOperationException("Ese plato ya está en cocina; no se puede quitar de la comanda.");
            if (comanda.DetallesComandas.Count <= 1)
                throw new InvalidOperationException("La comanda tiene que tener al menos un producto. Si no se va a usar, cancelala.");

            var eliminado = await _detalleComandaServices.DeleteAsync(comandaId, productoId);
            if (eliminado) await RecalcularYGuardarTotal(comandaId);
            return eliminado;
        }

        public async Task<bool> RecalcularYGuardarTotal(int comandaId)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda != null)
            {
                var detalles = await _comandaRepository.GetDetallesByComandaIdAsync(comandaId);
                comanda.Total = detalles.Sum(d => d.SubTotal);
                return await _comandaRepository.UpdateAsync(comanda);
            }
            return false;
        }

        // Cobro: la comanda pasa a Pagada con su medio de pago
        public async Task<bool> CerrarComandaAsync(int comandaId, int medioDePagoId)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda == null) return false;
            ValidarAbierta(comanda);

            var medios = await _comandaRepository.GetMediosDePagoAsync();
            if (!medios.Any(m => m.Id == medioDePagoId))
                throw new ArgumentException("Debe seleccionar un medio de pago válido.");

            // Recalculamos el total por seguridad antes de cerrar
            await RecalcularYGuardarTotal(comandaId);

            comanda.MedioDePagoId = medioDePagoId;
            comanda.Estado = EstadoComanda.Pagada;

            return await _comandaRepository.UpdateAsync(comanda);
        }

        public async Task<bool> CancelarComandaAsync(int comandaId)
        {
            var comanda = await _comandaRepository.GetByIdAsync(comandaId);
            if (comanda == null) return false;
            ValidarAbierta(comanda);

            comanda.Estado = EstadoComanda.Cancelada;
            return await _comandaRepository.UpdateAsync(comanda);
        }

        public async Task<IEnumerable<MedioDePagoDTO>> GetMediosDePagoAsync()
        {
            var medios = await _comandaRepository.GetMediosDePagoAsync();
            return medios.Select(m => new MedioDePagoDTO { Id = m.Id, Nombre = m.Tipo.ToString() });
        }

        public async Task<IEnumerable<DetalleComandaDTO>> GetDetallesByComandaIdAsync(int comandaId)
        {
            var detalles = await _comandaRepository.GetDetallesByComandaIdAsync(comandaId);

            return detalles.Select(d => new DetalleComandaDTO
            {
                IdComanda = d.ComandaId,
                IdProducto = d.ProductoId,
                ProductoNombre = d.Producto?.Nombre ?? $"#{d.ProductoId}",
                Cantidad = d.Cantidad,
                SubTotal = d.SubTotal,
                Estado = d.Estado,
                IdCocinero = d.CocineroId
            });
        }

        public async Task<IEnumerable<ComandaCocinaDTO>> GetComandasCocinaAsync()
        {
            var comandas = await _comandaRepository.GetAbiertasConProductosAsync();

            return comandas.Select(c => new ComandaCocinaDTO
            {
                Id = c.Id,
                IdMesa = c.MesaId,
                Fecha = c.Fecha,
                Detalles = c.DetallesComandas.Select(d => new DetalleCocinaDTO
                {
                    IdComanda = d.ComandaId,
                    IdProducto = d.ProductoId,
                    ProductoNombre = d.Producto?.Nombre ?? $"#{d.ProductoId}",
                    ProductoDescripcion = d.Producto?.Descripcion ?? string.Empty,
                    Cantidad = d.Cantidad,
                    Estado = d.Estado,
                    IdCocinero = d.CocineroId
                }).ToList()
            });
        }

        private static void ValidarAbierta(Comanda comanda)
        {
            if (comanda.Estado != EstadoComanda.Abierta)
                throw new InvalidOperationException($"La comanda #{comanda.Id} está {comanda.Estado.ToString().ToLower()} y ya no se puede modificar.");
        }
    }
}
