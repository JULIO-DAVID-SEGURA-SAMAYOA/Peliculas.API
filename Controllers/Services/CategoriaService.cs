using Peliculas.Api.DTOs;
using Peliculas.Api.Models;
using Peliculas.Api.Repositories;

namespace Peliculas.Api.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repo;

        public CategoriaService(ICategoriaRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CategoriaDto>> ListarCategoriasAsync()
        {
            var categorias = await _repo.ListarCategoriasAsync();
            return categorias.Select(MapToDto).ToList();
        }

        public async Task<CategoriaDto?> ObtenerCategoriaPorIdAsync(int id)
        {
            var categoria = await _repo.ObtenerCategoriaPorIdAsync(id);
            return categoria is null ? null : MapToDto(categoria);
        }

        public async Task<(bool ok, string? error, CategoriaDto? categoria)> CrearCategoriaAsync(CategoriaCreateDto dto)
        {
            var nombre = dto.Nombre.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
                return (false, "El nombre es obligatorio.", null);

            var existente = await _repo.ObtenerCategoriaPorNombreAsync(nombre);
            if (existente is  not null) 
                return (false,"Ya existe una categoría con ese nombre.", null);

            var categoria = new Categoria
            {
                Nombre = nombre,
                Descripcion = dto.Descripcion?.Trim()
            };

            var creada = await _repo .CrearCategoriaAsync(categoria);
            return (true, null, MapToDto(creada));
        }

        public async Task<(bool ok, string? error)> ActualizarCategoriaAsync(int id, CategoriaUpdateDto dto)
        {
            var categoria = await _repo.ObtenerCategoriaPorIdAsync(id);
            if (categoria is null) return (false, "Categoría no encontrada.");

            var nombre = dto.Nombre.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
                return (false, "el nombre es obligatorio.");

            var existente = await _repo.ObtenerCategoriaPorNombreAsync(nombre);
            if (existente is not null && existente.Id != id)
                return (false, "Ya existe otra categoría con ese nombre.");

            categoria.Nombre = nombre;
            categoria.Descripcion = dto.Descripcion?.Trim();

            await _repo.ActualizarCategoriaAsync(categoria);
            return (true, null);
        }
        
        public async Task<(bool ok, string? error)> EliminarCategoriaAsync(int id)
        {
            var categoria = await _repo.ObtenerCategoriaPorIdAsync(id);
            if (categoria is null) return (false, "Categoría no encontrada.");

            await _repo.EliminarCategoriaAsync(categoria);
            return (true, null);
        }

        private static CategoriaDto MapToDto(Categoria c) => new()
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Descripcion = c.Descripcion,
            FechaCreacion = c.FechaCreacion,
        };
    }
}