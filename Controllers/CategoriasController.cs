using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Peliculas.Api.DTOs;
using Peliculas.Api.Services;

namespace Peliculas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriasController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoriaDto>>> ListarCategorias()
            => Ok(await _service.ListarCategoriasAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoriaDto>> ObtenerCategoriaPorId(int id)
        {
            var categoria = await _service.ObtenerCategoriaPorIdAsync(id);
            if (categoria is null) return NotFound(new { mensaje = "Categoría no encontrada." });
            return Ok(categoria);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<CategoriaDto>> CrearCategoria([FromBody] CategoriaCreateDto dto)
        {
            var (ok, error, categoria) = await _service.CrearCategoriaAsync(dto);
            if (!ok) return BadRequest(new { mensaje = error });

            return CreatedAtAction(nameof(ObtenerCategoriaPorId), new { id = categoria!.Id }, categoria);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ActualizarCategoria(int id, [FromBody] CategoriaUpdateDto dto)
        {
            var (ok, error) = await _service.ActualizarCategoriaAsync(id, dto);
            if (!ok) return BadRequest(new { mensaje = error });

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarCategoria(int id)
        {
            var (ok, error) = await _service.EliminarCategoriaAsync(id);
            if (!ok) return BadRequest(new { mensaje = error });

            return NoContent();
        }
    }
}