using Microsoft.AspNetCore.Mvc;

namespace Day01G01.Controllers
{
    public class MoviesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
