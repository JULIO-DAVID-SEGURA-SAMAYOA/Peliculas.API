using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Peliculas.Api.Models
{
    public class Comentario
    {
        public int Id { get; set; }

        [Required, StringLength(500)]
        public string Texto { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(Pelicula))]
        public int PeliculaId { get; set; }
        public Pelicula? Pelicula { get; set; }

        [ForeignKey(nameof(Usuario))]
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}