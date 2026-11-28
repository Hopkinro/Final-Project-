using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinal.Data;

namespace MovieFinal.Controllers
{
    public class MoviesController : Controller
    {
        private MovieContext context { get; set; }
        public MoviesController(MovieContext ctx)
        {
            context = ctx;
        }
        public IActionResult Index()
        {
            return RedirectToAction("Movies", "Genres");
        }

        public IActionResult Movies()
        {
            var movies = context.Movies
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ToList();

            return View(movies);
        }

        public IActionResult Genres()
        {
            var genres = context.Genres
                .OrderBy(g => g.Name)
                .ToList();

            return View(genres);
        }

        public IActionResult PopularMovies()
        {
            var popularMovies = context.Movies
                .Include(m => m.Genre)
                .Where(m => m.Rating >= 4.0)
                .OrderBy(m => m.Rating)
                .ToList();
            return View(popularMovies);
        }

        public IActionResult RecommendedMovies()
        {
            return View();
        }

        public IActionResult ReleasingMovies()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            ViewBag.Genres =
                context.Genres.OrderBy(g => g.Name).ToList();

            return View("Edit", new Movie());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";

            ViewBag.Genres =
                context.Genres.OrderBy(g => g.Name).ToList();

            var movie = context.Movies.Find(id);

            return View(movie);
        }

        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            if (ModelState.IsValid)
            {
                if (movie.MovieId == 0)
                    context.Movies.Add(movie);
                else
                    context.Movies.Update(movie);

                context.SaveChanges();

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Action =
                    movie.MovieId == 0 ? "Add" : "Edit";

                ViewBag.Genres =
                    context.Genres.OrderBy(g => g.Name).ToList();

                return View(movie);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = context.Movies.Find(id);

            return View(movie);
        }

        [HttpPost]
        public IActionResult Delete(Movie movie)
        {
            context.Movies.Remove(movie);
            context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}