using Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly RestoFlowDbContext _context;

        public CategoriaRepository(RestoFlowDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Categoria>> GetAllAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Categoria> AddAsync(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<bool> UpdateAsync(Categoria categoria)
        {
            var existente = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == categoria.Id);
            if (existente == null) return false;

            existente.Nombre = categoria.Nombre;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
            if (existente == null) return false;

            _context.Categorias.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
