using System;
using MoviesAPI.Models;

namespace MoviesAPI.Services
{
    public interface IMovieService : ICrudService<Movie, int>
    {
        public string GetDirector();
        public void ChangeDirector();

        public bool Exists(int id);
    }
}
