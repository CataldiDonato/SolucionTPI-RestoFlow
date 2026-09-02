using Data;
using Domain.Model;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DTOs.DetalleComandaDTO;

namespace Application.Services
{
    public class DetalleComandaServices : IDetalleComandaServices
    {

        private readonly IDetalleComandaRepository _detalleComandaRepository;
        public DetalleComandaServices(IDetalleComandaRepository detalleRepository)
        {
            _detalleComandaRepository = detalleRepository;
        }

        public async Task<bool> CreateAsync(CrearDetallesComandaDTO dto)
        {
            if (dto != null)
            {
                var existe = await _detalleComandaRepository.GetByIdAsync(dto.IdComanda, dto.IdProducto);
                if (existe == null)
                {
                    var detalle = new CrearDetallesComandaDTO
                    {
                        IdComanda = dto.IdComanda,
                        IdProducto = dto.IdProducto,
                        Cantidad = dto.Cantidad,

                    };
                    var creado = await _detalleComandaRepository.AddAsync(detalle);
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> DeleteAsync(int comandaId, int productoID)
        {
            var existe = await _detalleComandaRepository.GetByIdAsync(comandaId, productoID);
            if (existe != null)
            {
                var borrado = await _detalleComandaRepository.DeleteAsync(comandaId, productoID);
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<DetalleComandaDTO>> GetAllAsync()
        {
            var detalles = await _detalleComandaRepository.GetAllAsync();

            return detalles.Select(d => new DetalleComandaDTO
            {
                IdComanda = d.ComandaId,
                IdProducto = d.ProductoId,
                Cantidad = d.Cantidad
            });
        }

        public async Task<DetalleComandaDTO?> GetByIdAsync(int comandaId, int productoID)
        {
            var detalle = await _detalleComandaRepository.GetByIdAsync(comandaId, productoID);
            if (detalle == null)
            {
                return null;
            }
            else
            {
                return new DetalleComandaDTO
                {
                    IdComanda = detalle.ComandaId,
                    IdProducto = detalle.ProductoId,
                    Cantidad = detalle.Cantidad
                };
            }
        }

        public async Task<bool> UpdateAsync(int comandaId, int productoID, DetalleComandaDTO dto)
        {
            var detalle = await _detalleComandaRepository.GetByIdAsync(comandaId, productoID);

            if (detalle != null)
            {
                detalle.Cantidad = dto.Cantidad;
                var actualizado = await _detalleComandaRepository.UpdateAsync(detalle);
                return true;
            }
            else
            {
                return false;

            }
        }
    }
}
