using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinal.Data;

namespace MovieFinal.Controllers
{
    public class MoviesController : Controller
    {
        private MovieContext _context { get; set; }
        public MoviesController(MovieContext ctx)
        {
            _context = ctx;
        }
        public IActionResult Index()
        {
            return RedirectToAction("Movies", "Genres");
        }

        public IActionResult Movies()
        {
            var movies = _context.Movies
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ToList();

            return View(movies);
        }

        public IActionResult Genres()
        {
            var genres = _context.Genres
                .OrderBy(g => g.Name)
                .ToList();

            return View(genres);
        }

        public IActionResult PopularMovies()
        {
            var popularMovies = _context.Movies
                .Include(m => m.Genre)
                .Where(m => m.Rating >= 4.0)
                .OrderBy(m => m.Rating)
                .ToList();

            return View(popularMovies);
        }

        public IActionResult RecommendedMovies()
        {
            List<string> movieNames = new List<string>
            {
                "Moonstruck",
                "Boyz in the Hood",
                "Scarface",
                "Maximum Overdrive",
                "Cars"
            };

            var recommendedMovies = _context.Movies
                .Where(m => movieNames.Contains(m.Name ?? ""))
                .OrderBy(m => m.Name)
                .ToList();

            return View(recommendedMovies);
        }

        public IActionResult ReleasingMovies()
        {
            var releasingMovies = _context.ReleasingMovies
                .Include(m => m.Genre)
                .OrderBy(m => m.ReleaseYear)
                .ToList();

            return View(releasingMovies);
        }
    }
}