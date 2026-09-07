using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public async Task<IEnumerable<ProductoDTO>> GetAllAsync()
        {
            var productos = await _productoRepository.GetAllWithDetailsAsync();
            return productos.Select(p => MapToDTO(p));
        }

        public async Task<ProductoDTO?> GetByIdAsync(int id)
        {
            var p = await _productoRepository.GetByIdWithDetailsAsync(id);
            if (p == null) return null;

            return MapToDTO(p);
        }

        public async Task<ProductoDTO> CreateAsync(CrearProductoDTO dto)
        {
            if (!Enum.TryParse<TipoProducto>(dto.Tipo, true, out var tipoEnum))
            {
                tipoEnum = TipoProducto.Plato; // Por defecto
            }

            var nuevoProducto = new Producto
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Tipo = tipoEnum,
                CategoriaId = dto.CategoriaId
            };


            var creado = await _productoRepository.AddAsync(nuevoProducto, dto.PrecioInicial);

            // Forzamos la obtención completa de la entidad guardada para tener la categoría cargada
            var productoGuardado = await _productoRepository.GetByIdWithDetailsAsync(creado.Id);
            return MapToDTO(productoGuardado!);
        }

        public async Task<bool> UpdateAsync(int id, ProductoDTO dto)
        {
            if (!Enum.TryParse<TipoProducto>(dto.Tipo, true, out var tipoEnum))
            {
                tipoEnum = TipoProducto.Plato;
            }

            var producto = new Producto
            {
                Id = id,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Tipo = tipoEnum,
                CategoriaId = dto.CategoriaId
            };

            var actualizado = await _productoRepository.UpdateAsync(producto);

            // Si el precio enviado es distinto al actual, generamos un cambio de precio histórico
            if (actualizado)
            {
                var original = await _productoRepository.GetByIdWithDetailsAsync(id);
                decimal precioActual = ObtenerPrecioActual(original!);
                if (dto.PrecioActual != precioActual)
                {
                    await _productoRepository.UpdatePriceAsync(id, dto.PrecioActual);
                }
            }

            return actualizado;
        }

        public async Task<bool> UpdatePriceAsync(int id, decimal nuevoPrecio)
        {
            return await _productoRepository.UpdatePriceAsync(id, nuevoPrecio);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _productoRepository.DeleteAsync(id);
        }

        // --- MÉTODOS DE MAPEADOS MANUALES AUXILIARES ---
        private static ProductoDTO MapToDTO(Producto p)
        {
            return new ProductoDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Tipo = p.Tipo.ToString(),
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre: string.Empty,   
                PrecioActual = ObtenerPrecioActual(p)
            };
        }

        private static decimal ObtenerPrecioActual(Producto p)
        {
            if (p.Precios == null || !p.Precios.Any()) return 0;

            // Buscamos el precio más reciente (el que tenga la FechaDesde más actual)
            return p.Precios
                .OrderByDescending(pr => pr.FechaDesde)
                .First()
                .Precio;
        }
    }
}