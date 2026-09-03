using Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly RestoFlowDbContext _context;

        public ProductoRepository(RestoFlowDbContext context)
        {
            _context = context;
        }

        public async Task<Producto> AddAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
            if (existente == null) return false;

            _context.Productos.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            return await _context.Productos
                .Include(p => p.Precios)
                .Include(c => c.Categoria)
                .ToListAsync();
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            return await _context.Productos
                .Include(pre => pre.Precios)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> UpdateAsync(Producto producto)
        {
            var existente = await _context.Productos.FirstOrDefaultAsync(p => p.Id == producto.Id);
            if (existente == null) return false;

            existente.descripcion(producto.Descripcion);
            existente.nombre(producto.Nombre);
            existente.tipo(producto.Tipo);
            existente.categoria(producto.Categoria);



            await _context.SaveChangesAsync();
            return true;
        }
    }
}
