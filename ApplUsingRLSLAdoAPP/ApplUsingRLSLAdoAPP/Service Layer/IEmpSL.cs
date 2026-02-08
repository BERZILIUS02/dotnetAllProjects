using ApplUsingRLSLAdoAPP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApplUsingRLSLAdoAPP.Service_Layer
{
    public interface IEmpSL
    {
        void AddEmployee(Employee emp);
        void UpdateEmployee(Employee emp);
        void DeleteEmployee(int id);
        Employee GetEmployee(int id);
        List<Employee> GetEmployees();
    }
}