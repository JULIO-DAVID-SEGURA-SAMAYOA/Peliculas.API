using Peliculas.Api.DTOs;

namespace Peliculas.Api.Services
{
    public interface IComentarioService
    {
        Task<List<ComentarioDto>> ListarPorPeliculaAsync(int peliculaId);
        Task<(bool ok, string? error, ComentarioDto? data)> CrearAsync(int usuarioId, ComentarioCreateDto dto);
    }
}