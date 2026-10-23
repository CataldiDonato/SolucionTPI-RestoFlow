using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly RestoFlowDbContext _context;

        public UsuarioRepository(RestoFlowDbContext context)
        {
            _context = context;
        }
        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _context.Usuarios.ToListAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario> AddAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<bool> UpdateAsync(Usuario usuario)
        {
            var existente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == usuario.Id);
            if (existente == null) return false;

            existente.nombre(usuario.Nombre);
            existente.contrasenia(usuario.Contrasenia);
            existente.email(usuario.Email);
            existente.rol(usuario.Rol);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (existente == null) return false;

            _context.Usuarios.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    
        // Un usuario con comandas (mozo) o platos cocinados (cocinero) no se puede borrar
        public async Task<bool> TieneMovimientosAsync(int id)
        {
            return await _context.Comandas.AnyAsync(c => c.MozoId == id)
                || await _context.DetallesComandas.AnyAsync(d => d.CocineroId == id);
        }
    }
}
