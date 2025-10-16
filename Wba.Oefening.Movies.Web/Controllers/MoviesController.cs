using Microsoft.AspNetCore.Mvc;
using Wba.Oefening.Movies.Core;
using Wba.Oefening.Movies.Web.ViewModels;

namespace Wba.Oefening.Movies.Web.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieRepository _movieRepository;
        public MoviesController()
        {
            _movieRepository = new MovieRepository();
        }
        public IActionResult Index()
        {
            //get the movies
            var movies = _movieRepository.GetMovies();
            //fill the model
            var moviesIndexViewModel = new MoviesIndexViewModel();
            moviesIndexViewModel.Movies = movies
                .Select(m => new MovieBaseViewModel
                {
                    Id = m.Id,
                    Value = m.Title,
                    Image = m.Image,
                });
            //pass to the view
            return View(moviesIndexViewModel);
        }
        public IActionResult ShowMovie(int id)
        {
            return View();
        }
    }
}
