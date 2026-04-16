namespace Peliculas.Api.DTOs
{
    public class ComentarioDto
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }

        public int PeliculaId { get; set; }
        public int UsuarioId { get; set; }
        public string UsuarioLogin { get; set; } = string.Empty;
    }
}