using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Peliculas.Api.DTOs;
using Peliculas.Api.Services;

namespace Peliculas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentariosController : ControllerBase
    {
        private readonly IComentarioService _service;

        public ComentariosController(IComentarioService service)
        {
            _service = service;
        }

        // Listar comentarios por película
        [HttpGet("pelicula/{peliculaId:int}")]
        public async Task<IActionResult> ListarPorPelicula(int peliculaId)
            => Ok(await _service.ListarPorPeliculaAsync(peliculaId));

        // Agregar comentario: requiere token
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Crear([FromBody] ComentarioCreateDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdStr)) return Unauthorized();

            var usuarioId = int.Parse(userIdStr);

            var (ok, error, data) = await _service.CrearAsync(usuarioId, dto);
            if (!ok) return BadRequest(new { mensaje = error });

            return Ok(data);
        }
    }
}