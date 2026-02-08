using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace WebAppfn.Controllers
{
    public class AddtionController : Controller
    {
        public IActionResult Index()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Index(Models.Addition addition)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Sum = addition.number1 + addition.number2;
                
            }
            return View(addition);
        }
    }
}
