using Microsoft.AspNetCore.Mvc;
using PruebaLogin.DTOs;
using PruebaLogin.Services;

namespace PruebaLogin.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService _service;

        public UsuariosController(UsuarioService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAll());
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var usuario = await _service.GetById(id);

            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }


        [HttpPost]
        public async Task<IActionResult> Post(
            UsuarioCreateDto dto)
        {
            var usuario = await _service.Create(dto);

            return Ok(usuario);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            long id,
            UsuarioUpdateDto dto)
        {
            if (!await _service.Update(id, dto))
                return NotFound();

            return Ok();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            if (!await _service.Delete(id))
                return NotFound();

            return Ok();
        }
    }
}