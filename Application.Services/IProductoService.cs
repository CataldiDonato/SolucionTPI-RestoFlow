using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTOs;

namespace Application.Services
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoDTO>> GetAllAsync();
        Task<ProductoDTO?> GetByIdAsync(int id);
        Task<ProductoDTO> CreateAsync(CrearProductoDTO dto);
        Task<bool> UpdateAsync(int id, ProductoDTO dto);
        Task<bool> UpdatePriceAsync(int id, decimal nuevoPrecio);
        Task<bool> DeleteAsync(int id);
    }
}
