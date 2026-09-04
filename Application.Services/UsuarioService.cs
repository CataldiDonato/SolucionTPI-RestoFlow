using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<IEnumerable<UsuarioDTO>> GetAllAsync()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();
            return usuarios.Select(u => new UsuarioDTO
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Email = u.Email,
                Rol = u.Rol.ToString()
            });
        }

        public async Task<UsuarioDTO?> GetByIdAsync(int id)
        {
            var u = await _usuarioRepository.GetByIdAsync(id);
            if (u == null) return null;

            return new UsuarioDTO
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Email = u.Email,
                Rol = u.Rol.ToString()
            };
        }

        public async Task<UsuarioDTO> CreateAsync(CrearUsuarioDTO dto)
        {
            if (!Enum.TryParse<RolUsuario>(dto.Rol, true, out var rolEnum))
            {
                rolEnum = RolUsuario.Mozo;
            }

            var nuevoUsuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                Contrasenia = PasswordHasher.Hash(dto.Contrasenia),
                Rol = rolEnum
            };

            var creado = await _usuarioRepository.AddAsync(nuevoUsuario);

            return new UsuarioDTO
            {
                Id = creado.Id,
                Nombre = creado.Nombre,
                Email = creado.Email,
                Rol = creado.Rol.ToString()
            };
        }

        public async Task<bool> UpdateAsync(int id, UsuarioDTO dto)
        {
            if (!Enum.TryParse<RolUsuario>(dto.Rol, true, out var rolEnum))
            {
                rolEnum = RolUsuario.Mozo;
            }

            var existente = await _usuarioRepository.GetByIdAsync(id);
            if (existente == null) return false;

            existente.Nombre = dto.Nombre;
            existente.Email = dto.Email;
            existente.Rol = rolEnum;

            return await _usuarioRepository.UpdateAsync(existente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _usuarioRepository.DeleteAsync(id);
        }

        public async Task<UsuarioDTO?> LoginAsync(LoginRequestDTO dto)
        {
            var usuario = await _usuarioRepository.GetByEmailAsync(dto.Email);
            if (usuario == null) return null;

            var contraseniaHasheada = PasswordHasher.Hash(dto.Contrasenia);
            if (usuario.Contrasenia != contraseniaHasheada)
            {
                return null;
            }

            return new UsuarioDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.Rol.ToString()
            };
        }
    }
}