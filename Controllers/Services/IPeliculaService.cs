using Peliculas.Api.DTOs;

namespace Peliculas.Api.Services
{
    public interface IPeliculaService
    {
        Task<List<PeliculaDto>> ListarPeliculasAsync();
        Task<PeliculaDto?> ObtenerPeliculaPorIdAsync(int id);
        Task<List<PeliculaDto>> BuscarPeliculasAsync(string texto);
        Task<(bool ok, string? error, PeliculaDto? pelicula)> CrearPeliculaAsync(PeliculaCreateDto dto);
        Task<(bool ok, string? error)> ActualizarPeliculaAsync(int id, PeliculaUpdateDto dto);
        Task<(bool ok, string? error)> EliminarPeliculaAsync(int id);
    }
}