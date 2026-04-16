using System.ComponentModel.DataAnnotations;

namespace Peliculas.Api.DTOs
{
    public class RegistroDto
    {
        [Required, StringLength(120)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string UsuarioLogin { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Password {  get; set; } = string.Empty;
    }
}