using System;
using Microsoft.EntityFrameworkCore;
using MoviesAPI.Data;
using MoviesAPI.Models;

namespace MoviesAPI.Services
{
    public class MovieService : IMovieService
    {
        private readonly MovieDbContext _context;

        public MovieService(MovieDbContext context)
        {
            _context = context;
        }

        public bool Exists(int id)
        {
            return _context.Movies.FirstOrDefault(m => m.Id == id) is not null;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<Movie> GetByIdAsync(int id)
        {
            return await _context.Movies.FirstAsync(m => m.Id == id);
        }

         public async Task AddAsync(Movie entity)
        {
            _context.Movies.Add(entity);
            await _context.SaveChangesAsync();
        }
        
        public void ChangeDirector()
        {
            throw new NotImplementedException();
        }

        public string GetDirector()
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(Movie entity)
        {
            _context.Movies.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
