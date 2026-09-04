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

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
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
            // Regla de negocio básica: comprobar nombre duplicado si lo requiere
            var nuevaCategoria = new Categoria
            {
                Nombre = dto.Nombre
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
            var categoria = new Categoria
            {
                Id = id,
                Nombre = dto.Nombre
            };

            return await _categoriaRepository.UpdateAsync(categoria);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _categoriaRepository.DeleteAsync(id);
        }
    }
}