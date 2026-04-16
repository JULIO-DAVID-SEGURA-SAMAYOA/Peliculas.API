using Peliculas.Api.DTOs;

namespace Peliculas.Api.Services
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> ListarCategoriasAsync();
        Task<CategoriaDto?> ObtenerCategoriaPorIdAsync(int id);
        Task<(bool ok, string? error, CategoriaDto? categoria)> CrearCategoriaAsync(CategoriaCreateDto dto);
        Task<(bool ok, string? error)> ActualizarCategoriaAsync(int id, CategoriaUpdateDto dto);
        Task<(bool ok, string? error)> EliminarCategoriaAsync(int id);
    }
}