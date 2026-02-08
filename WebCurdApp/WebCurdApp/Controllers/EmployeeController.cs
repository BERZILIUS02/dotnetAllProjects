using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using WebCurdApp.Models;

namespace WebCurdApp.Controllers
{
    public class EmployeeController : Controller
    {
        EmpRepo _empRepo;
        public EmployeeController(EmpRepo empRrepo)
        {
            _empRepo = empRrepo;
        }
        public IActionResult Index()
        {
            var employees = _empRepo.GetAllEmployee();
            return View(employees);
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
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employees = _empRepo.GetAllEmployee();

            var emp = employees.FirstOrDefault(e => e.Eid == id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }
        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            _empRepo.UpdateEmployee(emp);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employees = _empRepo.GetAllEmployee();
            var emp = employees.FirstOrDefault(e => e.Eid == id);
            if (emp == null)
            {
                _empRepo.DeleteEmployee(emp);
                return RedirectToAction("Index");
            }
            return View();
        }
    }

    }
