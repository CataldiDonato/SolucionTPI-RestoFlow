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

        // Reglas de negocio comunes al alta y a la modificación
        private async Task<RolUsuario> ValidarAsync(string nombre, string email, string rol, int? idActual = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(email) || !System.Text.RegularExpressions.Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("El email no tiene un formato válido.");
            if (!Enum.TryParse<RolUsuario>(rol, true, out var rolEnum) || !Enum.IsDefined(rolEnum))
                throw new ArgumentException("El rol debe ser Administrador, Mozo o Cocinero.");

            var existente = await _usuarioRepository.GetByEmailAsync(email.Trim());
            if (existente != null && existente.Id != idActual)
                throw new InvalidOperationException($"Ya existe un usuario con el email '{email.Trim()}'.");

            return rolEnum;
        }

        public async Task<UsuarioDTO> CreateAsync(CrearUsuarioDTO dto)
        {
            var rolEnum = await ValidarAsync(dto.Nombre, dto.Email, dto.Rol);
            if (string.IsNullOrWhiteSpace(dto.Contrasenia) || dto.Contrasenia.Length < 6)
                throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");
            dto.Nombre = dto.Nombre.Trim();
            dto.Email = dto.Email.Trim();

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
            var rolEnum = await ValidarAsync(dto.Nombre, dto.Email, dto.Rol, id);

            var existente = await _usuarioRepository.GetByIdAsync(id);
            if (existente == null) return false;

            existente.Nombre = dto.Nombre.Trim();
            existente.Email = dto.Email.Trim();
            existente.Rol = rolEnum;

            return await _usuarioRepository.UpdateAsync(existente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (await _usuarioRepository.TieneMovimientosAsync(id))
                throw new InvalidOperationException("No se puede eliminar el usuario porque tiene comandas o platos registrados a su nombre.");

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