
using System.ComponentModel.DataAnnotations;

namespace Peliculas.Api.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
    }
}