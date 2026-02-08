using Microsoft.AspNetCore.Mvc;

namespace ControllersAnd_Actions.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.data1 = "Welcome to the Home Page!";

            ViewBag.data2 = 25;
            ViewBag.data3 = DateTime.Now.ToShortDateString();
            string[] names = { "Alice", "Bob", "Charlie" };
            ViewBag.data4 = names;
            ViewBag.data5 = new List<string>()
            {
                "Cricket",
                "Football",
                "Hockey"
            };
            ViewData["MyName"] = "Berzilius";
            ViewBag.data6 = "welecome Berzilius";

            //ViewData["data1"] = "Welcome to the Home Page!";
            //ViewData["data2"] = 25;
            //ViewData["data3"] = DateTime.Now.ToLongDateString();

            //string[] names = { "Alice", "Bob", "Charlie" };
            //ViewData["data4"] = names;

            //ViewData["data5"] = new List<string>()
            //{
            //    "Cricket",
            //    "football",
            //    "hockey"
            //};


            return View();

        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
        public string Display()
        {
            return "welcome to berzilus club";
        }

        public int Displayid(int id)
        {
            return id;
        }
    }
}
