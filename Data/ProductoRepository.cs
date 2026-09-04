using Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        public async Task<IEnumerable<Producto>> GetAllWithDetailsAsync()
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Precios)
                .ToListAsync();
        }

        public async Task<Producto?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Precios)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Producto> AddAsync(Producto producto, decimal precioInicial)
        {
            var nuevoPrecio = new PrecioProducto
            {
                FechaDesde = DateTime.Now,
                Precio = precioInicial,
                Producto = producto
            };

            producto.Precios.Add(nuevoPrecio);

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task<bool> UpdateAsync(Producto producto)
        {
            var existente = await _context.Productos.FirstOrDefaultAsync(p => p.Id == producto.Id);
            if (existente == null) return false;

            existente.Nombre = producto.Nombre;
            existente.Descripcion = producto.Descripcion;
            existente.Tipo = producto.Tipo;
            if (producto.CategoriaId > 0)
            {
                existente.CategoriaId = producto.CategoriaId;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdatePriceAsync(int productoId, decimal nuevoPrecio)
        {
            var producto = await _context.Productos
                .Include(p => p.Precios)
                .FirstOrDefaultAsync(p => p.Id == productoId);

            if (producto == null) return false;

            var nuevoRegistroPrecio = new PrecioProducto
            {
                ProductoId = productoId,
                FechaDesde = DateTime.Now,
                Precio = nuevoPrecio
            };

            producto.Precios.Add(nuevoRegistroPrecio);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
            if (existente == null) return false;

            _context.Productos.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }

        // Métodos de compatibilidad por si alguna otra clase los sigue invocando
        public async Task<IEnumerable<Producto>> GetAllAsync() => await GetAllWithDetailsAsync();
        public async Task<Producto?> GetByIdAsync(int id) => await GetByIdWithDetailsAsync(id);
    }
}