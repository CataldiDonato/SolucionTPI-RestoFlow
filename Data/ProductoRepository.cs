using Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Productos.AddAsync(producto);
                await _context.SaveChangesAsync();

                var precioHistorico = new PrecioProducto
                {
                    ProductoId = producto.Id,
                    FechaDesde = DateTime.Now,
                    Precio = precioInicial
                };

                await _context.Set<PrecioProducto>().AddAsync(precioHistorico);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return producto;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
            if (existente == null) return false;

            // CORREGIDO: El borrado físico se hace acá, no en el Update
            _context.Productos.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            return await _context.Productos
                .Include(pre => pre.Precios)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> UpdateAsync(Producto producto)
        {
            // CORREGIDO: Se cambió 'id' por 'producto.Id' para resolver el CS0103
            var existente = await _context.Productos.FirstOrDefaultAsync(p => p.Id == producto.Id);
            if (existente == null) return false;

            // CORREGIDO: Modificamos las propiedades reales del producto en lugar de eliminarlo
            existente.Nombre = producto.Nombre;
            existente.Descripcion = producto.Descripcion;
            existente.Tipo = producto.Tipo;
            existente.CategoriaId = producto.CategoriaId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdatePriceAsync(int productoId, decimal nuevoPrecio)
        {
            var existeProducto = await _context.Productos.AnyAsync(p => p.Id == productoId);
            if (!existeProducto) return false;

            // Creamos un nuevo registro histórico de precio (requisito de la Fase 2)
            var nuevoPrecioHistorico = new PrecioProducto
            {
                ProductoId = productoId,
                FechaDesde = DateTime.Now,
                Precio = nuevoPrecio
            };

            await _context.Set<PrecioProducto>().AddAsync(nuevoPrecioHistorico);
            var resultado = await _context.SaveChangesAsync();
            return resultado > 0;
        }


        public async Task<bool> TieneVentasAsync(int id)
        {
            return await _context.DetallesComandas.AnyAsync(d => d.ProductoId == id);
        }

        public async Task<bool> ExisteEnCategoriaAsync(int categoriaId)
        {
            return await _context.Productos.AnyAsync(p => p.CategoriaId == categoriaId);
        }

        // esto se agrega porque está en el contrato de la interfaz
        public async Task<PrecioProducto?> GetPrecioActual(Producto producto)
        {
            await Task.Delay(1); // Simular asincronismo para cumplir con el Task de la interfaz
            if (producto.Precios == null || producto.Precios.Count == 0)
            {
                return null;
            }
            return producto.Precios
                .OrderByDescending(p => p.FechaDesde)
                .FirstOrDefault();
        }
    }
}