using Peliculas.Api.Models;

namespace Peliculas.Api.Repositories
{
    public interface IComentarioRepository
    {
        Task<List<Comentario>> ListarPorPeliculaAsync(int peliculaId);
        Task<Comentario> CrearAsync(Comentario comentario);
    }
}