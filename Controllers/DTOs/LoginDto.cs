using System.ComponentModel.DataAnnotations;

namespace Peliculas.Api.DTOs
{
    public class LoginDto
    {
        [Required, StringLength(80)]
        public string UsuarioLogin { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Password { get; set; } = string.Empty;
    }
}