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
                    Mensaje = "Usuario no existe"
                };
            }


            if (usuario.Estado == "B")
            {
                return new LoginResponse
                {
                    Exito = false,
                    Mensaje = "Usuario bloqueado",
                    Intentos = usuario.Intentos
                };
            }


            int limite = await _parametroService
                .GetInt("MAX_INTENTOS_LOGIN");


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


                return new LoginResponse
                {
                    Exito = false,
                    Mensaje = "Contraseña incorrecta",
                    Intentos = usuario.Intentos
                };
            }


            // Login correcto

            usuario.Intentos = 0;
            usuario.Estado = "A";
            usuario.FechaUltimoLogin = DateTime.UtcNow;


            await _context.SaveChangesAsync();


            // Generar token solamente después del password correcto
            var token = _jwtService.GenerarToken(usuario.Username);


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