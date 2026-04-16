using Microsoft.EntityFrameworkCore;
using Peliculas.Api.Data;
using Peliculas.Api.DTOs;
using Peliculas.Api.Models;
using Peliculas.Api.Repositories;

namespace Peliculas.Api.Services
{
    public class ComentarioService : IComentarioService
    {
        private readonly IComentarioRepository _repo;
        private readonly ApplicationDbContext _db;

        public ComentarioService(IComentarioRepository repo, ApplicationDbContext db)
        {
            _repo = repo;
            _db = db;
        }

        public async Task<List<ComentarioDto>> ListarPorPeliculaAsync(int peliculaId)
        {
            var comentarios = await _repo.ListarPorPeliculaAsync(peliculaId);

            return comentarios.Select(c => new ComentarioDto
            {
                Id = c.Id,
                Texto = c.Texto,
                FechaCreacion = c.FechaCreacion,
                PeliculaId = c.PeliculaId,
                UsuarioId = c.UsuarioId,
                UsuarioLogin = c.Usuario?.UsuarioLogin ?? ""
            }).ToList();
        }

        public async Task<(bool ok, string? error, ComentarioDto? data)> CrearAsync(int usuarioId, ComentarioCreateDto dto)
        {
            // Validar que exista la película
            var existePelicula = await _db.Peliculas.AnyAsync(p => p.Id == dto.PeliculaId);
            if (!existePelicula) return (false, "La película no existe.", null);

            var comentario = new Comentario
            {
                Texto = dto.Texto.Trim(),
                PeliculaId = dto.PeliculaId,
                UsuarioId = usuarioId
            };

            var creado = await _repo.CrearAsync(comentario);

            // Obtener usuarioLogin para devolverlo
            var userLogin = await _db.Usuarios
                .Where(u => u.Id == usuarioId)
                .Select(u => u.UsuarioLogin)
                .FirstOrDefaultAsync() ?? "";

            var outDto = new ComentarioDto
            {
                Id = creado.Id,
                Texto = creado.Texto,
                FechaCreacion = creado.FechaCreacion,
                PeliculaId = creado.PeliculaId,
                UsuarioId = creado.UsuarioId,
                UsuarioLogin = userLogin
            };

            return (true, null, outDto);
        }
    }
}