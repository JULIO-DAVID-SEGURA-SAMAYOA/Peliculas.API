using System.ComponentModel.DataAnnotations;

namespace Peliculas.Api.DTOs
{
    public class CategoriaUpdateDto
    {
        [Required, StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }
    }
}