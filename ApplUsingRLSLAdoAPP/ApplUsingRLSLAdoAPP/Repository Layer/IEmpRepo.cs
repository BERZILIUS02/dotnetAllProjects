using ApplUsingRLSLAdoAPP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApplUsingRLSLAdoAPP.Repository_Layer
{
    public interface IEmpRepo
    {
        void Insert(Employee emp);
        void Update(Employee emp);
        void Delete(int id);
        Employee GetById(int id);
        List<Employee> GetAll();
    }
}