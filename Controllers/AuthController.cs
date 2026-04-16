using Microsoft.AspNetCore.Mvc;
using Peliculas.Api.DTOs;
using Peliculas.Api.Services;

namespace Peliculas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroDto dto)
        {
            var (ok, error) = await _auth.RegistrarAsync(dto);
            if (!ok) return BadRequest(new { mensaje = error });
            return Ok(new { mensaje = "Usuario registrado correctamente." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var (ok, error, data) = await _auth.LoginAsync(dto);
            if (!ok) return Unauthorized(new { mensaje = error });
            return Ok(data);
        }
    }
}