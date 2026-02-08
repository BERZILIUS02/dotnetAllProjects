using Microsoft.AspNetCore.Mvc;

namespace MappMethodRputing.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
