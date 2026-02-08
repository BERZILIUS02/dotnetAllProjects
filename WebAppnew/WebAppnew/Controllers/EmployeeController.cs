using Microsoft.AspNetCore.Mvc;
using WebAppnew.Models;

namespace WebAppnew.Controllers
{
    public class EmployeeController : Controller
    {
        EmpRepo _empRepo;
        public EmployeeController(EmpRepo empRepo)
        {
            _empRepo=empRepo;
        }
        public IActionResult Index()
        {
            var empList = _empRepo.GetAllEmployees();
            return View(empList);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            _empRepo.AddEmployee(employee);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var empList = _empRepo.GetAllEmployees();
            var emp = empList.FirstOrDefault(e => e.Eid==id);
            return View(emp);
        }
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            _empRepo.UpdateEmployee(employee);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            _empRepo.DeleteEmployee(id);
            return RedirectToAction("Index");
        }
    }
}
