using app_turnos.Data;
using app_turnos.DTOs.Usuario;
using app_turnos.Interfaces;
using app_turnos.Models;
using Microsoft.EntityFrameworkCore;
using app_turnos.Enums;
using app_turnos.Exceptions;
using BCrypt.Net;

namespace app_turnos.Services
{
    public class UsuarioService : IUsuarioService
    {
        public readonly ApplicationDbContext _context;

        public UsuarioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async  Task<UsuarioListadoDto?> ActualizarAsync(Guid idUsuario, Guid idComercio, UsuarioActualizarDto dto)
        {
            var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.IdUsuario == idUsuario &&
                u.IdComercio == idComercio);

            if (usuario == null)
            {
                throw new AppException("El usuario no existe.");
            }

            if (!Enum.TryParse<RolUsuario>(dto.Rol, true, out var rol))
            {
                throw new AppException("Rol inválido.");
            }

            var emailExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.Email == dto.Email &&
                u.IdUsuario != idUsuario);
            
            if (emailExiste)
            {
                throw new AppException("El email ya está registrado.");
            }

            usuario.NombreUsuario = dto.NombreUsuario;
            usuario.Email = dto.Email;
            usuario.Rol = rol.ToString();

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

            if (!existe)
            {
                throw new AppException("El comercio no existe.");
            }

            if (emailExiste)
            {
                throw new AppException("El email ya está registrado.");
            }

            if (!Enum.TryParse<RolUsuario>(dto.Rol,true,out var rol))
            {
                 throw new AppException("Rol inválido.");
            }

            var usuario = new Usuario
            {
                NombreUsuario = dto.NombreUsuario,
                Email = dto.Email,
                Rol = rol.ToString(),
                IdComercio = idComercio,

                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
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

        public async Task<bool> EliminarAsync(Guid idUsuario, Guid idComercio)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario && u.IdComercio == idComercio);  

            if (usuario == null)
            {
                throw new AppException("El usuario no existe.");
            }

            var tieneTurnos = await _context.Turnos
                .AnyAsync(t => t.IdUsuarioCreador == idUsuario);

            if (tieneTurnos)
            {
                throw new AppException(
                    "No se puede eliminar el usuario porque tiene turnos asociados.");
            }

            try
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new AppException(
                    "No fue posible eliminar el usuario porque está siendo utilizado por otros registros.");
            }

            return true;
        }

        public async Task<UsuarioListadoDto?> ObtenerPorIdAsync(Guid idUsuario , Guid idComercio)
        {
            var usuario = await _context.Usuarios
                .Where(u => u.IdUsuario == idUsuario && u.IdComercio == idComercio)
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
