using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public interface ICategoriaRepository
    {
        //  Task<IEnumerable<Domain.Model.Categoria>> GetAllAsync();
        // Task<Domain.Model.Categoria?> GetByIdAsync(int id);
        //  Task<Domain.Model.Categoria> AddAsync(Domain.Model.Categoria categoria);
        // Task<bool> UpdateAsync(Domain.Model.Categoria categoria);

        Task<IEnumerable<Categoria>> GetAllAsync();

        Task<Categoria?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(Categoria categoria);
        Task<Categoria> AddAsync(Categoria categoria);
        Task<bool> DeleteAsync(int id);
    }
}
