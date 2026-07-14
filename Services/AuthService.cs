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
        private readonly JwtService _jwtService;

        public AuthService(
            AppDbContext context,
            ParametroService parametroService,
            JwtService jwtService)
        {
            _context = context;
            _parametroService = parametroService;
            _jwtService = jwtService;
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

            var token = _jwtService.GenerarToken(usuario.Username);

            if (usuario.Estado == "B")
            {
                //throw new Exception("Usuario bloqueado");
                return new LoginResponse
                {
                    Exito = false,
                    Mensaje = "Usuario bloqueado",
                    Intentos = usuario.Intentos
                };
            }

            int limite = await _parametroService.GetInt("MAX_INTENTOS_LOGIN");

            bool passwordCorrecta = BCrypt.Net.BCrypt.Verify(
                request.Password,
                usuario.PasswordHash
            );

            if (!passwordCorrecta)
            {
                usuario.Intentos++;

                if (usuario.Intentos >= limite)
                {
                    usuario.Estado = "B";
                }

                await _context.SaveChangesAsync();

                //throw new Exception(
                //    $"Contraseña incorrecta. Intentos: {usuario.IntentosFallidos}/{limite}"
                //);
                return new LoginResponse
                {
                    Exito = false,
                    Mensaje = "Contraseña incorrecta",
                    Intentos = usuario.Intentos
                };
            }

            usuario.FechaUltimoLogin = DateTime.UtcNow;//DateTime.Now;
            usuario.Intentos = 0;
            usuario.Estado = "A";

            await _context.SaveChangesAsync();

            return new LoginResponse
            {
                Exito = true,
                Mensaje = "Login correcto",
                Usuario = usuario.Nombre,
                Intentos = usuario.Intentos,
                Token = token
            };
        }
    }
}