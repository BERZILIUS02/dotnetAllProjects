using ApplUsingRLSLAdoAPP.Models;
using ApplUsingRLSLAdoAPP.Repository_Layer;
using System.Collections.Generic;

namespace ApplUsingRLSLAdoAPP.Service_Layer
{
    public class EmpSL : IEmpSL
    {
        private readonly IEmpRepo _empRepo;

        // DEFAULT constructor (used by Controller)
        public EmpSL()
        {
            _empRepo = new EmpRepo();   // ✅ FIX
        }

        // OPTIONAL constructor (for future DI / unit testing)
        public EmpSL(IEmpRepo empRepo)
        {
            _empRepo = empRepo;
        }

        private void CalculateDA(Employee emp)
        {
            emp.DA = emp.Salary * 0.10M;
            emp.HRA = emp.Salary * 0.25M;
            emp.TSalary = emp.Salary + emp.DA + emp.HRA;
        }

        public void AddEmployee(Employee emp)
        {
            CalculateDA(emp);
            _empRepo.Insert(emp);
        }

        public void UpdateEmployee(Employee emp)
        {
            CalculateDA(emp);
            _empRepo.Update(emp);
        }

        public void DeleteEmployee(int id)
        {
            _empRepo.Delete(id);
        }

        public Employee GetEmployee(int id)
        {
            return _empRepo.GetById(id);
        }

        public List<Employee> GetEmployees()
        {
            return _empRepo.GetAll();
        }
    }
}
