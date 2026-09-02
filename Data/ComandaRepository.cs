using Domain.Model;
using Microsoft.EntityFrameworkCore; //Agregarlo para poder usar el ToListAsync() y FindAsync() en los métodos de la clase ComandaRepository
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class ComandaRepository
    {
        private readonly RestoFlowDbContext _context; //Esto conecta con la base de datos

        public ComandaRepository(RestoFlowDbContext context) //Transformamos la base de datos en un objeto para poder manipularla
        {
            _context = context;
        }

        public async Task<IEnumerable<Comanda>> GetAllAsync()
        {
            return await _context.Comandas.ToListAsync();

        }
        public async Task<Comanda?> GetByIdAsync(int id)
        {
            return await _context.Comandas.FindAsync(id);
        }
        public async Task<Comanda> AddAsync(Comanda comanda)
        {
            _context.Comandas.Add(comanda); //No lo escribio en un solo codigo porque asi puedo manejar mejor el agregado y su guardado, sino me queda raro el codigo y no puedo manejarlo bien
            await _context.SaveChangesAsync();
            return comanda;
        }
        public async Task<bool> UpdateAsync(Comanda comanda) // como solo cargo, solo muestro TRUE si fue todo bie y FALSE si no
        {
            var existente = await _context.Comandas.FindAsync(comanda.Id);
            if (existente != null)
            {
                comanda.Id = existente.Id;
                comanda.Fecha = existente.Fecha;
                comanda.Estado = existente.Estado;
                comanda.MesaId = existente.MesaId;
                comanda.MozoId = existente.MozoId;
                comanda.MedioDePagoId = existente.MedioDePagoId;

                await _context.SaveChangesAsync();
                return true;
            }
            else 
            {
                return false;
            }
        }
        public async Task<bool> DeleteAsync(Comanda comanda) //Lo mismo que en el de arriba
        {
            var existente = await _context.Comandas.FindAsync(comanda.Id);
            if (existente != null)
            {
                _context.Comandas.Remove(existente);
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
