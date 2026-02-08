using DirectorListApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DirectorListApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DirectorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DirectorController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Director
        [HttpGet]
        public IActionResult GetAllDirectors()
        {
            var directors = _context.Directors
                .Include(d => d.Movies)
                .ToList();

            return Ok(directors);
        }

        // GET: api/Director/{id}/movies
        [HttpGet("{id}/movies")]
        public IActionResult GetMoviesByDirector(int id)
        {
            var director = _context.Directors
                .Where(d => d.DirectorId == id)
                .Select(d => new
                {
                    d.DirectorId,
                    d.DirectorName,
                    Movies = d.Movies.Select(m => new 
                    { 
                        m.MovieId, 
                        m.Title,
                        m.HeroName,
                        m.HeroineName
                    }).ToList()
                })
                .FirstOrDefault();

            if (director == null)
                return NotFound(new { message = "Director not found" });

            return Ok(director.Movies);
        }

        // POST: api/Director
        [HttpPost]
        public IActionResult AddDirector(Director director)
        {
            _context.Directors.Add(director);
            _context.SaveChanges();
            return Ok(director);
        }

        // POST: api/Director/add-movie
        [HttpPost("add-movie")]
        public IActionResult AddMovie(Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
            return Ok(movie);
        }

        // PUT: api/Director/{id}
        [HttpPut("update-director/{id}")]
        public IActionResult UpdateDirector(int id, Director director)
        {
            if (id != director.DirectorId)
            {
                return BadRequest(new { message = "Director ID mismatch" });
            }

            var existingDirector = _context.Directors.Find(id);
            if (existingDirector == null)
            {
                return NotFound(new { message = "Director not found" });
            }

            existingDirector.DirectorName = director.DirectorName;
            // Update other properties as needed

            _context.Entry(existingDirector).State = EntityState.Modified;
            _context.SaveChanges();

            return Ok(existingDirector);
        }

        [HttpPut("update-movie/{id}")]
        public IActionResult UpdateMovie(int id,Movie movie)
        {
            if (id!=movie.MovieId)
            {
                return BadRequest(new { message = "Movie ID mismatch" });
            }
            var existingMovie = _context.Movies.Find(id);
            if (existingMovie == null)
            {
                return NotFound(new { message = "Movie not found" });
            }
            existingMovie.Title = movie.Title;
            existingMovie.HeroName = movie.HeroName;
            existingMovie.HeroineName = movie.HeroineName;
            _context.Entry(existingMovie).State = EntityState.Modified;
            _context.SaveChanges();
            return Ok(existingMovie);

        }

    }
}
