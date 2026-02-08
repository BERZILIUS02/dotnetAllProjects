
using Microsoft.Data.SqlClient;

namespace WebAppnew.Models
{
    public class EmpRepo
    {
        string connectionString;
        public EmpRepo(IConfiguration configurtaion)
        {
            connectionString=configurtaion.GetConnectionString("getcon")!;
        }
        public void AddEmployee(Employee employee)
        { 
            SqlConnection con= new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_insert", con);
            cmd.CommandType=System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@eid", employee.Eid);
            cmd.Parameters.AddWithValue("@ename", employee.Ename);
            cmd.Parameters.AddWithValue("@sal",employee.Salary);
            cmd.ExecuteNonQuery();
            con.Close();    
        }

        public List<Employee>GetAllEmployees()
        {
            List<Employee> emp = new List<Employee>();
            SqlConnection con= new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_view", con);
            cmd.CommandType=System.Data.CommandType.StoredProcedure;
            SqlDataReader rdr= cmd.ExecuteReader();
            while(rdr.Read())
            {
                Employee e = new Employee();
                e.Eid= Convert.ToInt32(rdr["Eid"]);
                e.Ename= rdr["Ename"].ToString();
                e.Salary= Convert.ToDecimal(rdr["Salary"]);
                emp.Add(e);
            }
            con.Close();
            return emp;
        }
        public void UpdateEmployee(Employee employee)
        {
            SqlConnection con= new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_update", con);
            cmd.CommandType=System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@eid", employee.Eid);
            cmd.Parameters.AddWithValue("@ename", employee.Ename);
            cmd.Parameters.AddWithValue("@sal",employee.Salary);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void DeleteEmployee(int id)
        {
            SqlConnection con= new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_delete", con);
            cmd.CommandType=System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@eid", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }

    }
}
