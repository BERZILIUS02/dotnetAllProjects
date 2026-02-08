using ApplIcUsingRLSL.SL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ApplIcUsingRLSL.Controllers
{
    public class EmpController : Controller
    {
        EmpSL empSl;
        public EmpController()
        {
            empSl = new EmpSL();
        }

        // GET: Emp
        public ActionResult Index()
        {
            var empList = empSl.GetAllEmps();
            return View(empList);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Models.Emp emp)
        {
            if (ModelState.IsValid)
            {
                empSl.AddEmp(emp);
                return RedirectToAction("Index");
            }

            return View(emp);
        }
        [HttpDelete]
        public ActionResult Delete(int Eid)
        {
            empSl.DeleteEmp(Eid);
            return RedirectToAction("Index");
        }
    }
}