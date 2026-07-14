
using Microsoft.AspNetCore.Mvc;
using PruebaLogin.Services;
using PruebaLogin.DTOs;

namespace PruebaLogin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   

    public class AuthController : ControllerBase
    {
        //private readonly AppDbContext _context;
        //private readonly ParametroService _parametroService;
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var resultado = await _authService.Login(request);

            if (!resultado.Exito)
            {
                return Unauthorized(resultado);
            }

            return Ok(resultado);
        }
    }
}