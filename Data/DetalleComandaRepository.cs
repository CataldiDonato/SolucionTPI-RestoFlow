using Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    internal class DetalleComandaRepository
    {
        private readonly RestoFlowDbContext _context; //Esto conecta con la base de datos

        public DetalleComandaRepository(RestoFlowDbContext context) //Transformamos la base de datos en un objeto para poder manipularla
        {
            _context = context;
        }

        public async Task<IEnumerable<DetalleComanda>> GetAllAsync()
        {
            return await _context.DetallesComandas.ToListAsync();

        }
        public async Task<DetalleComanda?> GetByIdAsync(int Comandaid, int ProductoID)
        {
            return await _context.DetallesComandas.FindAsync(Comandaid, ProductoID);
        }
        public async Task<DetalleComanda> AddAsync(DetalleComanda detalleComanda)
        {
            _context.DetallesComandas.Add(detalleComanda); //No lo escribio en un solo codigo porque asi puedo manejar mejor el agregado y su guardado, sino me queda raro el codigo y no puedo manejarlo bien
            await _context.SaveChangesAsync();
            return detalleComanda;
        }

        public async Task<bool> DeleteAsync(DetalleComanda detalleComanda) //Lo mismo que en el de arriba
        {
            var existente = await _context.DetallesComandas.FindAsync(detalleComanda.ComandaId);
            if (existente != null)
            {
                _context.DetallesComandas.Remove(existente);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
