using Microsoft.EntityFrameworkCore;
using PruebaLogin.Data;
using PruebaLogin.DTOs;
using PruebaLogin.Models;

namespace PruebaLogin.Services
{
    public class UsuarioService
    {
        private readonly AppDbContext _context;

        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<List<Usuario>> GetAll()
        {
            return await _context.Usuarios
                .OrderBy(x => x.Username)
                .ToListAsync();
        }


        public async Task<Usuario?> GetById(long id)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(x => x.Id == id);
        }


        public async Task<Usuario> Create(UsuarioCreateDto dto)
        {
            var usuario = new Usuario
            {
                Username = dto.Username,
                Nombre = dto.Nombre,

                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),

                Estado = "A",
                Intentos = 0,

                FechaCreacion = DateTime.UtcNow,
                UsuarioCreacion = dto.UsuarioCreacion
            };

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            return usuario;
        }


        public async Task<bool> Update(long id, UsuarioUpdateDto dto)
        {
            var usuario = await GetById(id);

            if (usuario == null)
                return false;


            usuario.Nombre = dto.Nombre;
            usuario.Estado = dto.Estado;

            if (!string.IsNullOrEmpty(dto.Password))
            {
                usuario.PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }


            usuario.FechaModificacion = DateTime.UtcNow;
            usuario.UsuarioModificacion = dto.UsuarioModificacion;


            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool> Delete(long id)
        {
            var usuario = await GetById(id);

            if (usuario == null)
                return false;


            // Mejor baja lógica
            usuario.Estado = "I";
            usuario.FechaModificacion = DateTime.UtcNow;


            await _context.SaveChangesAsync();

            return true;
        }
    }
}