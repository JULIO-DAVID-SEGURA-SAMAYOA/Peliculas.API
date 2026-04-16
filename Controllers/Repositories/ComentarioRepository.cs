using Microsoft.EntityFrameworkCore;
using Peliculas.Api.Data;
using Peliculas.Api.Models;

namespace Peliculas.Api.Repositories
{
    public class ComentarioRepository : IComentarioRepository
    {
        private readonly ApplicationDbContext _db;

        public ComentarioRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Comentario>> ListarPorPeliculaAsync(int peliculaId)
        {
            return await _db.Comentarios
                .AsNoTracking()
                .Include(c => c.Usuario)
                .Where(c => c.PeliculaId == peliculaId)
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();
        }

        public async Task<Comentario> CrearAsync(Comentario comentario)
        {
            _db.Comentarios.Add(comentario);
            await _db.SaveChangesAsync();
            return comentario;
        }
    }
}