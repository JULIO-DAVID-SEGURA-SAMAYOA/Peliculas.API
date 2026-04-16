using System.ComponentModel.DataAnnotations;

namespace Peliculas.Api.DTOs
{
    public class PeliculaUpdateDto
    {
        [Required, StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(600)]
        public string? Sinopsis { get; set; }

        [Range(1888, 2100)]
        public int Anio { get; set; }

        [Required]
        public int CategoriaId { get; set; }
    }
}