using Peliculas.Api.DTOs;
using Peliculas.Api.Models;
using Peliculas.Api.Repositories;

namespace Peliculas.Api.Services
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IPeliculaRepository _repoPeliculas;
        private readonly ICategoriaRepository _repoCategorias;

        public PeliculaService(IPeliculaRepository repoPeliculas, ICategoriaRepository repoCategoria)
        {
            _repoPeliculas = repoPeliculas;
            _repoCategorias = repoCategoria;
        }

        public async Task<List<PeliculaDto>> ListarPeliculasAsync()
        {
            var peliculas = await _repoPeliculas.ListarPeliculasAsync();
            return peliculas.Select(MapToDto).ToList();
        }

        public async Task<PeliculaDto?> ObtenerPeliculaPorIdAsync(int id)
        {
            var pelicula = await _repoPeliculas.ObtenerPeliculaPorIdAsync(id);
            return pelicula is null ? null : MapToDto(pelicula);
        }

        public async Task<List<PeliculaDto>> BuscarPeliculasAsync(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return new List<PeliculaDto>();

            var pelicula = await _repoPeliculas.BuscarPeliculasAsync(texto);
            return pelicula.Select(MapToDto).ToList();
        }

        public async Task<(bool ok, string? error, PeliculaDto? pelicula)> CrearPeliculaAsync(PeliculaCreateDto dto)
        {
            var categoria = await _repoCategorias.ObtenerCategoriaPorIdAsync(dto.CategoriaId);
            if (categoria is null)
                return (false, "La categoría indicada no existe.", null);

            var pelicula = new Pelicula
            {
                Titulo = dto.Titulo.Trim(),
                Sinopsis = dto.Sinopsis?.Trim(),
                Anio = dto.Anio,
                CategoriaId = dto.CategoriaId
            };

            var creada = await _repoPeliculas.CrearPeliculaAsync(pelicula);

            var recargada = await _repoPeliculas.ObtenerPeliculaPorIdAsync(creada.Id);
            return (true, null, MapToDto(recargada!));
        }

        public async Task<(bool ok, string? error)> ActualizarPeliculaAsync(int id, PeliculaUpdateDto dto)
        {
            var pelicula = await _repoPeliculas.ObtenerPeliculaPorIdAsync(id);
            if (pelicula is null) return (false, "Película no encontrada.");

            var categoria = await _repoCategorias.ObtenerCategoriaPorIdAsync(dto.CategoriaId);
            if (categoria is null) return (false, "La categoría indicada no existe.");

            pelicula.Titulo = dto.Titulo.Trim();
            pelicula.Sinopsis = dto.Sinopsis?.Trim();
            pelicula.Anio = dto.Anio;
            pelicula.CategoriaId = dto.CategoriaId;

            await _repoPeliculas.ActualizarPeliculaAsync(pelicula);
            return (true, null);
        }

        public async Task<(bool ok, string? error)> EliminarPeliculaAsync(int id)
        {
            var pelicula = await _repoPeliculas.ObtenerPeliculaPorIdAsync(id);
            if (pelicula is null) return (false, "Película no encontrada.");

            await _repoPeliculas.EliminarPeliculaAsync(pelicula);
            return (true, null);
        }

        private static PeliculaDto MapToDto(Pelicula p) => new()
        {
            Id = p.Id,
            Titulo = p.Titulo,
            Sinopsis = p.Sinopsis,
            Anio = p.Anio,
            CategoriaId = p.CategoriaId,
            CategoriaNombre = p.Categoria?.Nombre ?? ""
        };
    }
}