using Peliculas.Api.Models;

namespace Peliculas.Api.Repositories
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> ListarCategoriasAsync();
        Task<Categoria?> ObtenerCategoriaPorIdAsync(int id);
        Task<Categoria?> ObtenerCategoriaPorNombreAsync(string nombre);
        Task<Categoria> CrearCategoriaAsync(Categoria categoria);
        Task ActualizarCategoriaAsync(Categoria categoria);
        Task EliminarCategoriaAsync(Categoria categoria);
    }
}