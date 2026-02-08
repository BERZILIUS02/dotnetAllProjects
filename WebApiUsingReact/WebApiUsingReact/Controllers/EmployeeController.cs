using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiUsingReact.Models;

namespace WebApiUsingReact.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        EmpDbContext _empDbContext;
        public EmployeeController(EmpDbContext empDbContext)
        {
            _empDbContext = empDbContext;
        }
        [HttpGet]
        public IActionResult GetEmployees( )
        {
            var employees = _empDbContext.Emps.ToList();
            return Ok(employees);
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            var emp = _empDbContext.Emps.Find(id);
            if (emp == null)
                return NotFound(new { message = "Not Found" });

            return Ok(emp);
        }
        [HttpPost]
        public IActionResult AddEmployee(Emp emp)
        {
            _empDbContext.Emps.Add(emp);
            _empDbContext.SaveChanges();
            //return Ok("Employee Added Successfully");
            return Ok(new { message = "Employee Added Successfully", emp });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Emp emp)
        {
            var existingEmp = _empDbContext.Emps.Find(id);
            if (existingEmp == null)
            {
                return NotFound("Employee Not Found");
            }
            existingEmp.Name = emp.Name;
            existingEmp.Position = emp.Position;
            existingEmp.Salary = emp.Salary;
            _empDbContext.SaveChanges();
            //return Ok("Employee Updated Successfully");
            return Ok(new { message = "Employee Updated Successfully" });
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = _empDbContext.Emps.Find(id);
            if (emp == null)
            {
                return NotFound("Employee Not Found");
            }
            _empDbContext.Emps.Remove(emp);
            _empDbContext.SaveChanges();
            //return Ok("Employee Deleted Successfully");
            return Ok(new { message = "Deleted Successfully" });
        }
    }
}
