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
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IProductoRepository _productoRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository, IProductoRepository productoRepository)
        {
            _categoriaRepository = categoriaRepository;
            _productoRepository = productoRepository;
        }

        // Reglas de negocio: nombre obligatorio, de hasta 50 caracteres y sin repetir
        private async Task ValidarNombreAsync(string nombre, int? idActual = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio.");
            if (nombre.Trim().Length > 50)
                throw new ArgumentException("El nombre de la categoría no puede superar los 50 caracteres.");

            var categorias = await _categoriaRepository.GetAllAsync();
            if (categorias.Any(c => c.Id != idActual && c.Nombre.Trim().Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Ya existe una categoría llamada '{nombre.Trim()}'.");
        }

        public async Task<IEnumerable<CategoriaDTO>> GetAllAsync()
        {
            var categorias = await _categoriaRepository.GetAllAsync();
            return categorias.Select(c => new CategoriaDTO
            {
                Id = c.Id,
                Nombre = c.Nombre
            });
        }

        public async Task<CategoriaDTO?> GetByIdAsync(int id)
        {
            var c = await _categoriaRepository.GetByIdAsync(id);
            if (c == null) return null;

            return new CategoriaDTO
            {
                Id = c.Id,
                Nombre = c.Nombre
            };
        }

        public async Task<CategoriaDTO> CreateAsync(CrearCategoriaDTO dto)
        {
            await ValidarNombreAsync(dto.Nombre);

            var nuevaCategoria = new Categoria
            {
                Nombre = dto.Nombre.Trim()
            };

            var creada = await _categoriaRepository.AddAsync(nuevaCategoria);

            return new CategoriaDTO
            {
                Id = creada.Id,
                Nombre = creada.Nombre
            };
        }

        public async Task<bool> UpdateAsync(int id, CategoriaDTO dto)
        {
            await ValidarNombreAsync(dto.Nombre, id);

            var categoria = new Categoria
            {
                Id = id,
                Nombre = dto.Nombre.Trim()
            };

            return await _categoriaRepository.UpdateAsync(categoria);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (await _productoRepository.ExisteEnCategoriaAsync(id))
                throw new InvalidOperationException("No se puede eliminar la categoría porque tiene productos asociados. Primero mové o eliminá esos productos.");

            return await _categoriaRepository.DeleteAsync(id);
        }
    }
}