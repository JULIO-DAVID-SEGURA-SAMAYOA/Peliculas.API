using Peliculas.Api.Models;

namespace Peliculas.Api.Repositories
{
    public interface IPeliculaRepository
    {
        Task<List<Pelicula>> ListarPeliculasAsync();
        Task<Pelicula?> ObtenerPeliculaPorIdAsync(int id);
        Task<List<Pelicula>> BuscarPeliculasAsync(string texto);
        Task<Pelicula> CrearPeliculaAsync(Pelicula pelicula);
        Task ActualizarPeliculaAsync(Pelicula pelicula);
        Task EliminarPeliculaAsync(Pelicula pelicula);
    }
}