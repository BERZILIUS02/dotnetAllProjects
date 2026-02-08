using Microsoft.AspNetCore.Mvc;
using WebEmployee.Models;

namespace WebEmployee.Controllers
{
    public class EmployeeController : Controller
    {
        EmpRepo _empRepo;
        public EmployeeController(EmpRepo empRepo)
        {
            _empRepo = empRepo;
        }
        public IActionResult Index()
        {
            var emplist = _empRepo.GetAllEmployees();
            return View(emplist);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            _empRepo.AddEmployee(emp);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var emplist = _empRepo.GetAllEmployees();
            var emp = emplist.FirstOrDefault(e => e.Eid == id);
            return View(emp);
        }
        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            _empRepo.UpdateEmployee(emp);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            _empRepo.DeleteEmployee(id);
            return RedirectToAction("Index");
        }
    }
  }
