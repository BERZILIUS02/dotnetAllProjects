
using Microsoft.Data.SqlClient;
namespace WebEmployee.Models
{
    public class EmpRepo
    {
        string connectionString;
        public EmpRepo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("getcon")!;
        }
        public void AddEmployee(Employee emp)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_insert", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@eid", emp.Eid);
                cmd.Parameters.AddWithValue("@ename", emp.Ename);
                cmd.Parameters.AddWithValue("@sal", emp.Salary);
                cmd.ExecuteNonQuery();
                con.Close();
            
        }
        public List<Employee> GetAllEmployees()
        {
            List<Employee> emplist = new List<Employee>();
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_view", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                Employee emp = new Employee();
                emp.Eid = Convert.ToInt32(rdr["Eid"]);
                emp.Ename = rdr["Ename"].ToString();
                emp.Salary = Convert.ToDecimal(rdr["Salary"]);
                emplist.Add(emp);
            }
            con.Close();
            return emplist;
        }
        public void UpdateEmployee(Employee emp)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_update", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@eid", emp.Eid);
                cmd.Parameters.AddWithValue("@ename", emp.Ename);
                cmd.Parameters.AddWithValue("@sal", emp.Salary);
                cmd.ExecuteNonQuery();
                con.Close();

        }
        public void DeleteEmployee(int id)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_delete", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@eid", id);
                cmd.ExecuteNonQuery();
                con.Close();
        }



    }
}
 