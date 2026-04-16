using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Peliculas.Api.Models
{
    public class Pelicula
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(600)]
        public string? Sinopsis { get; set; }

        public int Anio { get; set; }

        [ForeignKey(nameof(Categoria))]
        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }
    }
}