using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaLogin.Data;
using PruebaLogin.DTOs;

namespace PruebaLogin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(x => x.Username == request.Username);


            if (usuario == null)
            {
                return Unauthorized("Usuario no existe");
            }

            if (usuario.Bloqueado == "S")
            {
                return Unauthorized("Usuario bloqueado");
            }

            bool passwordCorrecta = BCrypt.Net.BCrypt.Verify(
                request.Password,
                usuario.PasswordHash
            );

            if (!passwordCorrecta)
            {
                usuario.IntentosFallidos++;

                if (usuario.IntentosFallidos >= 5)
                {
                    usuario.Bloqueado = "S";
                }

                await _context.SaveChangesAsync();

                return Unauthorized("Contraseña incorrecta, Strike nro:" + usuario.IntentosFallidos.ToString());
            }

            usuario.FechaUltimoLogin = DateTime.Now;
            usuario.IntentosFallidos = 0;
            usuario.Bloqueado = "N";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Login correcto",
                usuario = usuario.Nombre
            });

        }
    }
}