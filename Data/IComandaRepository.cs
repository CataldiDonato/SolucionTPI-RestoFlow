using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public interface IComandaRepository
    {
        Task<IEnumerable<Comanda>>  GetAllAsync();
        Task<Comanda?> GetByIdAsync(int id);
        Task<Comanda> AddAsync(Comanda comanda);
        Task<bool> DeleteAsync(int id);

    }
}
