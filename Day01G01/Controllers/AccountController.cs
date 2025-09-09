using Microsoft.AspNetCore.Mvc;

namespace Empty_ProjectG01.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult SignIn()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}