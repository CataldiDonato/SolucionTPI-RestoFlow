using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class DetalleComandaServices : IDetalleComandaServices
    {
        private readonly IDetalleComandaRepository _detalleComandaRepository;
        private readonly IProductoService _productoServices;

        public DetalleComandaServices(IDetalleComandaRepository detalleRepository,IProductoService productoServices)
        {
            _detalleComandaRepository = detalleRepository;
            _productoServices = productoServices;
        }

        public async Task<bool> CreateAsync(CrearDetallesComandaDTO dto)
        {
            if (dto == null) return false;

            var existe = await _detalleComandaRepository.GetByIdAsync(dto.IdComanda, dto.IdProducto);

            // Busca el precio actual del producto en la BD
            //float precioUnitario = await _productoServices.(funcion para conseguir el precio)

            if (existe == null)
            {
                // Crea el registro calculando y congelando el SubTotal
                var nuevoDetalle = new DetalleComanda
                {
                    ComandaId = dto.IdComanda,
                    ProductoId = dto.IdProducto,
                    Cantidad = dto.Cantidad,
                    //SubTotal = dto.Cantidad * precioUnitario, 
                    Estado = EstadoDetalleComanda.Pendiente
                };

                await _detalleComandaRepository.AddAsync(nuevoDetalle);
                return true;
            }
            else
            {
                // Si ya existe el producto en esa comanda, suma la cantidad y recalculamos el SubTotal
                existe.Cantidad += dto.Cantidad;
                //existe.SubTotal = existe.Cantidad * precioUnitario;

                return await _detalleComandaRepository.UpdateAsync(existe);
            }
        }

        public async Task<bool> DeleteAsync(int comandaId, int productoId)
        {
            return await _detalleComandaRepository.DeleteAsync(comandaId, productoId);
        }

        public async Task<IEnumerable<DetalleComandaDTO>> GetAllAsync()
        {
            var detalles = await _detalleComandaRepository.GetAllAsync();

            return detalles.Select(d => new DetalleComandaDTO
            {
                IdComanda = d.ComandaId,
                IdProducto = d.ProductoId,
                Cantidad = d.Cantidad,
                SubTotal = d.SubTotal,
                Estado = d.Estado,             // 👉 AHORA SÍ MAPEA EL ESTADO
                IdCocinero = d.CocineroId      // 👉 AHORA SÍ MAPEA EL COCINERO
            });
        }

        public async Task<DetalleComandaDTO?> GetByIdAsync(int comandaId, int productoId)
        {
            var detalle = await _detalleComandaRepository.GetByIdAsync(comandaId, productoId);
            if (detalle == null) return null;

            return new DetalleComandaDTO
            {
                IdComanda = detalle.ComandaId,
                IdProducto = detalle.ProductoId,
                Cantidad = detalle.Cantidad,
                SubTotal = detalle.SubTotal,
                Estado = detalle.Estado,             // 👉 MAPEA EL ESTADO
                IdCocinero = detalle.CocineroId      // 👉 MAPEA EL COCINERO
            };
        }

        public async Task<bool> UpdateAsync(int comandaId, int productoId, DetalleComandaDTO dto)
        {
            var detalle = await _detalleComandaRepository.GetByIdAsync(comandaId, productoId);

            if (detalle != null)
            {   
                //decimal precioUnitario = await _detalleComandaRepository.ObtenerPrecioProductoAsync(productoId);

                detalle.Cantidad = dto.Cantidad;
                //detalle.SubTotal = dto.Cantidad * precioUnitario; // ✅ Recalcula SubTotal al cambiar cantidad

                return await _detalleComandaRepository.UpdateAsync(detalle);
            }
            return false;
        }

        public async Task<bool> CambiarEstadoPlatoAsync(int comandaId, int productoId, EstadoDetalleComanda nuevoEstado, int? cocineroId = null)
        {
            var detalle = await _detalleComandaRepository.GetByIdAsync(comandaId, productoId);
            if (detalle == null) return false;

            // Asignamos el nuevo estado
            detalle.Estado = nuevoEstado;

            // Si se pasa a 'En_Preparacion' o 'Finalizada' y viene el ID del cocinero, lo asignamos
            if (cocineroId.HasValue)
            {
                detalle.CocineroId = cocineroId.Value;
            }

            return await _detalleComandaRepository.UpdateAsync(detalle);
        }
    }
}