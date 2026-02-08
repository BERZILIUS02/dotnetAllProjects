using Microsoft.AspNetCore.Mvc;

namespace WebAppfn.Controllers
{
    public class UserController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Models.FullNameModal model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PersonName =model.FirstName + model.LastName + model.Age;
             
                
             
                return View();
            }
            
            return View();
        }
    }
}
