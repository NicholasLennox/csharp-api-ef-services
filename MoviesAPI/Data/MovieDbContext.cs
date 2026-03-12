using System;
using Microsoft.EntityFrameworkCore;
using MoviesAPI.Models;

namespace MoviesAPI.Data
{
    public class MovieDbContext : DbContext
    {
        public DbSet<Movie> Movies { get; set; }

        public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Title = "The Dark Knight", Genre = "Action", Director = "Christopher Nolan" },
                new Movie { Id = 2, Title = "Pulp Fiction", Genre = "Crime", Director = "Quentin Tarantino" },
                new Movie { Id = 3, Title = "Inception", Genre = "Sci-Fi", Director = "Christopher Nolan" },
                new Movie { Id = 4, Title = "The Shawshank Redemption", Genre = "Drama", Director = "Frank Darabont" },
                new Movie { Id = 5, Title = "The Matrix", Genre = "Sci-Fi", Director = "The Wachowskis" }
            );
        }

    }
}
