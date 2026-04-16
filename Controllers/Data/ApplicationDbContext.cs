using Microsoft.EntityFrameworkCore;
using Peliculas.Api.Models;

namespace Peliculas.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Pelicula> Peliculas => Set<Pelicula>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Comentario> Comentarios => Set<Comentario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>()
                .HasIndex(c => c.Nombre)
                .IsUnique();

            modelBuilder.Entity<Pelicula>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Peliculas)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Pelicula)
                .WithMany()
                .HasForeignKey(c => c.PeliculaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}