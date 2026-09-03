using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public interface IProductoRepository
    {
        Task<IEnumerable<Domain.Model.Producto>> GetAllAsync();
        Task<Domain.Model.Producto?> GetByIdAsync(int id);
        Task<Domain.Model.Producto> AddAsync(Domain.Model.Producto producto);
        Task<bool> UpdateAsync(Domain.Model.Producto producto);
        Task<bool> DeleteAsync(int id);

    }
}
