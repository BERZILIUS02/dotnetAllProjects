using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApplUsingRLSLAdoAPP.Models
{
    public class Employee
    {
        public int Eid { get; set; }
        public string Ename { get; set; }
        public decimal Salary { get; set; }
        public decimal DA { get; set; }
        public decimal HRA { get; set; }
        public decimal TSalary { get; set; }
    }
}