using Microsoft.EntityFrameworkCore;
using Peliculas.Api.Data;
using Peliculas.Api.Models;

namespace Peliculas.Api.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoriaRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<List<Categoria>> ListarCategoriasAsync()
            =>  _db.Categorias.AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        public Task<Categoria?> ObtenerCategoriaPorIdAsync(int id)
            => _db.Categorias.FirstOrDefaultAsync(c => c.Id == id);

        public Task<Categoria?> ObtenerCategoriaPorNombreAsync(string nombre)
            => _db.Categorias.FirstOrDefaultAsync(c => c.Nombre == nombre);

        public async Task<Categoria> CrearCategoriaAsync(Categoria categoria)
        {
            _db.Categorias.Add(categoria);
            await _db.SaveChangesAsync();
            return categoria;
        }

        public async Task ActualizarCategoriaAsync(Categoria categoria)
        {
            _db.Categorias.Update(categoria);
            await _db.SaveChangesAsync();
        }

        public async Task EliminarCategoriaAsync(Categoria categoria)
        {
            _db.Categorias.Remove(categoria);
            await _db.SaveChangesAsync();
        }

        public Task EliminarCatgoriaAsync(Categoria categoria)
        {
            throw new NotImplementedException();
        }
    }
}