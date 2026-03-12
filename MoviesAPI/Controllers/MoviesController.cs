using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Data;
using MoviesAPI.Models;
using MoviesAPI.Services;

namespace MoviesAPI.Controllers
{
    [Route("api/v1/movies")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        // Dependency injection pattern
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }
        // SOLI - D

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAll()
        {
            return Ok(await _movieService.GetAllAsync());
        }

        // GET api/movies/:id

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if(!_movieService.Exists(id))
            {
                return NotFound();
            }

            // Return it
            return Ok(await _movieService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Add(Movie movie)
        {
            await _movieService.AddAsync(movie);

            return CreatedAtAction(nameof(GetById), new { id = movie.Id}, movie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Movie updatedMovie)
        {
            if(!_movieService.Exists(id))
            {
                return NotFound();
            }

            await _movieService.UpdateAsync(updatedMovie);

            return NoContent();
        }
    }
}
