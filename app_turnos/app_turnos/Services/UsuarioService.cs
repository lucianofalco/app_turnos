using app_turnos.Data;
using app_turnos.DTOs.Usuario;
using app_turnos.Interfaces;
using app_turnos.Models;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Services
{
    public class UsuarioService : IUsuarioService
    {
        public readonly ApplicationDbContext _context;

        public UsuarioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async  Task<UsuarioListadoDto?> ActualizarAsync(Guid id_usuario, UsuarioActualizarDto dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id_usuario);
            if (usuario == null) return null;

            usuario.NombreUsuario = dto.NombreUsuario;
            usuario.Email = dto.Email;
            usuario.Rol = dto.Rol;

            await _context.SaveChangesAsync();

            var usuariodto = new UsuarioListadoDto()
            {
                idUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                email = usuario.Email,
                rol = usuario.Rol
            };

            return usuariodto;
        }

        public async Task<UsuarioListadoDto?> CrearAsync(Guid idComercio, UsuarioCrearDto dto)
        {
            var existe = await _context.Comercios.AnyAsync(c => c.IdComercio == idComercio);

            var emailExiste = await _context.Usuarios
                .AnyAsync(u => u.Email == dto.Email);

            if (!existe || emailExiste)
            {
                return null;
            }

            var usuario = new Usuario
            {
                NombreUsuario = dto.NombreUsuario,
                Email = dto.Email,
                Rol = dto.Rol,
                IdComercio = idComercio,

                // TODO: Reemplazar por BCrypt antes de implementar Login.
                PasswordHash = dto.Password
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            var usuarioDto = new UsuarioListadoDto
            {
                idUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                email = usuario.Email,
                rol = usuario.Rol
            };

            return usuarioDto;
        }

        public async Task<bool> EliminarAsync(Guid id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            
            if (usuario == null) return false;

            try
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ) {
                return false;
            }
            return true;
        }

        public async Task<UsuarioListadoDto?> ObtenerPorIdAsync(Guid id)
        {
            var usuario = await _context.Usuarios
                .Where(u => u.IdUsuario == id)
                .Select(u => new UsuarioListadoDto
                {
                    idUsuario = u.IdUsuario,
                    NombreUsuario = u.NombreUsuario,
                    email = u.Email,
                    rol = u.Rol
                })
                .FirstOrDefaultAsync();
            return usuario;
        }

        public async Task<IEnumerable<UsuarioListadoDto>> ObtenerTodosAsync(Guid idComercio)
        {
            var usuarios = await _context.Usuarios
                .Where(u => u.IdComercio == idComercio)
                .Select(u => new UsuarioListadoDto
                {
                    idUsuario = u.IdUsuario,
                    NombreUsuario = u.NombreUsuario,
                    email = u.Email,
                    rol = u.Rol
                })
                .ToListAsync();
            return usuarios;
        }
    }
}
