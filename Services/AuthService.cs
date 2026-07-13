using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using PruebaLogin.Data;
using PruebaLogin.DTOs;

namespace PruebaLogin.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly ParametroService _parametroService;

        public AuthService(
            AppDbContext context,
            ParametroService parametroService)
        {
            _context = context;
            _parametroService = parametroService;
        }

        public async Task<LoginResponse> Login(LoginRequest request)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(x => x.Username == request.Username);

            if (usuario == null)
            {
                return new LoginResponse
                {
                    Exito = false,
                    Mensaje = "Usuario no existe",
                };
            }

            if (usuario.Bloqueado == "S")
            {
                //throw new Exception("Usuario bloqueado");
                return new LoginResponse
                {
                    Exito = false,
                    Mensaje = "Usuario bloqueado",
                    Intentos = usuario.IntentosFallidos
                };
            }

            int limite = await _parametroService.GetInt("MAX_INTENTOS_LOGIN");

            bool passwordCorrecta = BCrypt.Net.BCrypt.Verify(
                request.Password,
                usuario.PasswordHash
            );

            if (!passwordCorrecta)
            {
                usuario.IntentosFallidos++;

                if (usuario.IntentosFallidos >= limite)
                {
                    usuario.Bloqueado = "S";
                }

                await _context.SaveChangesAsync();

                //throw new Exception(
                //    $"Contraseña incorrecta. Intentos: {usuario.IntentosFallidos}/{limite}"
                //);
                return new LoginResponse
                {
                    Exito = false,
                    Mensaje = "Contraseña incorrecta",
                    Intentos = usuario.IntentosFallidos
                };
            }

            usuario.FechaUltimoLogin = DateTime.UtcNow;//DateTime.Now;
            usuario.IntentosFallidos = 0;
            usuario.Bloqueado = "N";

            await _context.SaveChangesAsync();

            return new LoginResponse
            {
                Exito = true,
                Mensaje = "Login correcto",
                Usuario = usuario.Nombre
            };
        }
    }
}