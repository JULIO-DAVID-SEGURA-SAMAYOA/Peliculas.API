using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Peliculas.Api.Data;

namespace Peliculas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public UsuariosController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var users = await _db.Usuarios
                .AsNoTracking()
                .Select(u => new { u.Id, u.NombreCompleto, u.UsuarioLogin, u.Rol })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPut("{id:int}/rol")]
        public async Task<IActionResult> CambiarRol(int id, [FromBody] string rol)
        {
            rol = (rol ?? "").Trim();
            if (rol != "Administrador" && rol != "Usuario")
                return BadRequest(new { mensaje = "Rol inválido. Use: Administrador o Usuario." });

            var user = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound(new { mensaje = "Usuario no encontrado." });

            user.Rol = rol;
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Rol actualizado.", user.Id, user.UsuarioLogin, user.Rol });
        }
    }
}