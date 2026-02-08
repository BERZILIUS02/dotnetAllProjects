using EFcoreCodeFirstApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EFcoreCodeFirstApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmpDbContext _dbContext;
        public EmployeeController(EmpDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(Models.EmpModal objEmpmodal)
        {
            _dbContext.Employees.Add(objEmpmodal);
            _dbContext.SaveChanges();
            return View();
        }
    }
}
