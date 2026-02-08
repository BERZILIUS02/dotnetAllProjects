using ApplUsingRLSLAdoAPP.Models;
using ApplUsingRLSLAdoAPP.Service_Layer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ApplUsingRLSLAdoAPP.Controllers
{
    public class EmployeeController : Controller
    {
        EmpSL _empSL = new EmpSL();
        public ActionResult Index()
        {
            return View(_empSL.GetEmployees());
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Employee emp)
        {
            _empSL.AddEmployee(emp);
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var emp = _empSL.GetEmployee(id);
            return View(emp);
        }
        [HttpPost]
        public ActionResult Edit(Employee emp)
        {
            _empSL.UpdateEmployee(emp);
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            _empSL.DeleteEmployee(id);
            return RedirectToAction("Index");
        }

    }
}