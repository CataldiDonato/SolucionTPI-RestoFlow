using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public interface IProductoRepository
    {
        /*  Task<IEnumerable<Domain.Model.Producto>> GetAllAsync();
          Task<Domain.Model.Producto?> GetByIdAsync(int id);
          Task<Domain.Model.Producto> AddAsync(Domain.Model.Producto producto);
          Task<bool> UpdateAsync(Domain.Model.Producto producto);
          Task<bool> DeleteAsync(int id);
          */

        Task<IEnumerable<Producto>> GetAllWithDetailsAsync();
        Task<Producto?> GetByIdWithDetailsAsync(int id);
        Task<Producto> AddAsync(Producto producto, decimal precioInicial);
        Task<bool> UpdateAsync(Producto producto);
        Task<bool> UpdatePriceAsync(int productoId, decimal nuevoPrecio);
        Task<bool> DeleteAsync(int id);
        Task AddAsync(Producto nuevoProducto, object precioInicial);
    }
}
