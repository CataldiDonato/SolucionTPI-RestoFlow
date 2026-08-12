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
                nombre = u.Nombre,
                email = u.Email,
                rol = u.Rol
            });
        }

        public async Task<UsuarioDTO?> GetByIdAsync(int id)
        {
            var u = await _usuarioRepository.GetByIdAsync(id);
            if (u == null) return null;

            return new UsuarioDTO
            {
                Id = u.Id,
                nombre = u.Nombre,
                email = u.Email,
                rol = u.Rol
            };
        }

        public async Task<UsuarioDTO> CreateAsync(CrearUsuarioDTO dto)
        {
        
            var nuevoUsuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                Contrasenia = PasswordHasher.Hash(dto.Contrasenia),
                Rol = dto.Rol
            };

            var creado = await _usuarioRepository.AddAsync(nuevoUsuario);

            return new UsuarioDTO
            {
                Id = creado.Id,
                nombre = creado.Nombre,
                email = creado.Email,
                rol = creado.Rol
            };
        }

        public async Task<bool> UpdateAsync(int id, UsuarioDTO dto)
        {
        
            var existente = await _usuarioRepository.GetByIdAsync(id);
            if (existente == null) return false;

            existente.Nombre = dto.nombre;
            existente.Email = dto.email;
            existente.Rol = dto.rol;

            return await _usuarioRepository.UpdateAsync(existente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _usuarioRepository.DeleteAsync(id);
        }

        public async Task<UsuarioDTO?> LoginAsync(LoginRequestDTO dto)
        {
            // 1. Buscamos al usuario por su email
            var usuario = await _usuarioRepository.GetByEmailAsync(dto.Email);
            if (usuario == null) return null; // No existe el email

            var contraseniaHasheada = PasswordHasher.Hash(dto.Contrasenia);

            // Comparamos los dos hashes resultantes [1.1.10]
            if (usuario.Contrasenia != contraseniaHasheada)
            {
                return null; // Contraseña incorrecta
            }

            // 3. Login exitoso: Devolvemos el DTO (¡sin contraseña!) para usar en la sesión de WinForms
            return new UsuarioDTO
            {
                Id = usuario.Id,
                nombre = usuario.Nombre,
                email = usuario.Email,
                rol = usuario.Rol
            };
        }
    }
}