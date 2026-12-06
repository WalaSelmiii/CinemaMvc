using Microsoft.EntityFrameworkCore;
using CinemaMvc.Models;


namespace CinemaMvc.Data;
public class ApplicationDbContext : DbContext
{
 public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
 : base(options) { }
 public DbSet<Movie> Movies => Set<Movie>();
 public DbSet<Genre> Genres => Set<Genre>();
 protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Genre>().HasData(
        new Genre { Id = 1, Name = "Action" },
        new Genre { Id = 2, Name = "Drame" },
        new Genre { Id = 3, Name = "Comédie" }
    );


    modelBuilder.Entity<Movie>().HasData(
new Movie { Id = 1, Name = "Harry Potter", GenreId = 1 },
new Movie { Id = 2, Name = "Avatar",       GenreId = 1 },
new Movie { Id = 3, Name = "Star Wars",    GenreId = 1 },
new Movie { Id = 5, Name = "Inception", GenreId = 1, IsAvailable = true },
new Movie { Id = 6, Name = "Gladiator", GenreId = 2, IsAvailable = true },
new Movie { Id = 7, Name = "Interstellar", GenreId = 3, IsAvailable = true }
    );
}

}