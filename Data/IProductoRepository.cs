using Domain.Model;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Data
{
    public interface IProductoRepository
    {
        Task<IEnumerable<Producto>> GetAllWithDetailsAsync();
        Task<Producto?> GetByIdWithDetailsAsync(int id);
        Task<Producto> AddAsync(Producto producto, decimal precioInicial);
        Task<bool> UpdateAsync(Producto producto);
        Task<bool> UpdatePriceAsync(int productoId, decimal nuevoPrecio);
        Task<bool> DeleteAsync(int id);

        Task<PrecioProducto> GetPrecioActual(Producto producto);
        Task<bool> TieneVentasAsync(int id);
        Task<bool> ExisteEnCategoriaAsync(int categoriaId);
    }
}