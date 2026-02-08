using ApplIcUsingRLSL.RL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApplIcUsingRLSL.SL
{
    public class EmpSL
    {
        EmpRL empRepo;
        public EmpSL()
        {
            empRepo = new EmpRL();
        }
                

        public int AddEmp(Models.Emp emp)
        { 
            emp.DA= emp.Salary * 0.20m;
            emp.Hra= emp.Salary * 0.40m;
            emp.Tsal= emp.Salary + emp.DA + emp.Hra;
            int i=empRepo.AddEmp(emp);
            return i;
        }
        public int DeleteEmp(int Eid)
        {
           int i=empRepo.DeleteEmp(Eid);
            return i;
        }
        public int UpdateEmp(Models.Emp emp)
        {
           int i =empRepo.UpdateEmp(emp);
            return i;
        }
        public List<Models.Emp> GetAllEmps()
        {
            List<Models.Emp> empList = empRepo.GetAllEmps();
            return empList;
        }
    }


    
}