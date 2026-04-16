using System.ComponentModel.DataAnnotations;

namespace Peliculas.Api.DTOs
{
    public class ComentarioCreateDto
    {
        [Required, StringLength(500)]
        public string Texto { get; set; } = string.Empty;

        [Required]
        public int PeliculaId { get; set; }
    }
}