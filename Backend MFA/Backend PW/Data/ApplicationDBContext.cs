using Microsoft.EntityFrameworkCore;
using U2_ProyectoBackend.Models;

namespace U2_ProyectoBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Genero> Generos { get; set; }
        public DbSet<Contenido> Contenidos { get; set; }
        public DbSet<Calificacion> Calificaciones { get; set; }
        public DbSet<Favorito> Favoritos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Calificacion>()
                .Property(c => c.Puntuacion)
                .HasPrecision(3, 1);  

            modelBuilder.Entity<Calificacion>()
                .HasKey(c => new { c.IdUsuario, c.IdContenido });

            modelBuilder.Entity<Favorito>()
                .HasKey(f => new { f.IdUsuario, f.IdContenido });

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Calificacion>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint("CK_Puntuacion", "Puntuacion >= 1 AND Puntuacion <= 5"));
            });


            modelBuilder.Entity<Contenido>()
                .HasOne(c => c.Genero)
                .WithMany()
                .HasForeignKey(c => c.IdGenero);

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { IdUsuario = 1, Nombre = "Ana Sofia Lopez", Correo = "ana.sofia@email.com", Contrasena = "123456", FechaRegistro = DateTime.Now },
                new Usuario { IdUsuario = 2, Nombre = "Carlos Mendoza", Correo = "cmendoza@email.com", Contrasena = "123456", FechaRegistro = DateTime.Now },
                new Usuario { IdUsuario = 3, Nombre = "Lucia Fernandez", Correo = "lucia.fer@email.com", Contrasena = "123456", FechaRegistro = DateTime.Now },
                new Usuario { IdUsuario = 4, Nombre = "Roberto Sanchez", Correo = "roberto.s@email.com", Contrasena = "123456", FechaRegistro = DateTime.Now },
                new Usuario { IdUsuario = 5, Nombre = "Valeria Torres", Correo = "val.torres@email.com", Contrasena = "123456", FechaRegistro = DateTime.Now }
            );

            modelBuilder.Entity<Genero>().HasData(
                new Genero { IdGenero = 1, Nombre = "Accion" },
                new Genero { IdGenero = 2, Nombre = "Comedia" },
                new Genero { IdGenero = 3, Nombre = "Drama" },
                new Genero { IdGenero = 4, Nombre = "Ciencia Ficcion" },
                new Genero { IdGenero = 5, Nombre = "Terror" },
                new Genero { IdGenero = 6, Nombre = "Romance" },
                new Genero { IdGenero = 7, Nombre = "Documental" },
                new Genero { IdGenero = 8, Nombre = "Animacion" },
                new Genero { IdGenero = 9, Nombre = "Rock" },
                new Genero { IdGenero = 10, Nombre = "Pop" },
                new Genero { IdGenero = 11, Nombre = "Hip Hop" },
                new Genero { IdGenero = 12, Nombre = "Electronica" },
                new Genero { IdGenero = 13, Nombre = "Jazz" },
                new Genero { IdGenero = 14, Nombre = "Clasica" }
            );

            modelBuilder.Entity<Contenido>().HasData(
                new Contenido { IdContenido = 1, Titulo = "Mad Max: Furia en el camino", TipoContenido = "Pelicula", IdGenero = 1, FechaLanzamiento = new DateTime(2015, 5, 15) },
                new Contenido { IdContenido = 2, Titulo = "Duro de Matar", TipoContenido = "Pelicula", IdGenero = 1, FechaLanzamiento = new DateTime(1988, 7, 15) },
                new Contenido { IdContenido = 3, Titulo = "Supercool", TipoContenido = "Pelicula", IdGenero = 2, FechaLanzamiento = new DateTime(2007, 8, 17) },
                new Contenido { IdContenido = 4, Titulo = "El Padrino", TipoContenido = "Pelicula", IdGenero = 3, FechaLanzamiento = new DateTime(1972, 3, 24) },
                new Contenido { IdContenido = 5, Titulo = "Matrix", TipoContenido = "Pelicula", IdGenero = 4, FechaLanzamiento = new DateTime(1999, 3, 31) },
                new Contenido { IdContenido = 6, Titulo = "Interestelar", TipoContenido = "Pelicula", IdGenero = 4, FechaLanzamiento = new DateTime(2014, 11, 7) },
                new Contenido { IdContenido = 7, Titulo = "The Office", TipoContenido = "Serie", IdGenero = 2, FechaLanzamiento = new DateTime(2005, 3, 24) }
            );
        }
    }
}