using Microsoft.Data.SqlClient;
using System.Drawing.Imaging;
namespace WebCurdApp.Models
{
    public class EmpRepo
    {
        private string connectionString;
        public EmpRepo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DedaultConnection")!;
        }
        public void AddEmployee(Employee emp)
        {
            SqlConnection con= new SqlConnection(connectionString);
            con.Open();
            string query = "insert into Employee values(@Eid,@Ename,@Salary)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Eid", emp.Eid);
            cmd.Parameters.AddWithValue("@Ename", emp.Ename);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.ExecuteNonQuery();
        }
        public List<Employee> GetAllEmployee()
        {
            List<Employee> employees = new List<Employee>();
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "select * from Employee";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                
                employees.Add(new Employee
                {
                    Eid = Convert.ToInt32(reader["Eid"]),
                    Ename = reader["Ename"].ToString()!,
                    Salary = Convert.ToDecimal(reader["Salary"])
                });
            }
        
            return employees;

        }
        public void UpdateEmployee(Employee emp) 
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "update Employee set Ename=@Ename,Salary=@Salary,Eid=@Eid";
            SqlCommand cmd=new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Eid", emp.Eid);
            cmd.Parameters.AddWithValue("@Ename", emp.Ename);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.ExecuteNonQuery();

        }
        public void DeleteEmployee(Employee emp) 
        {
            SqlConnection con=new SqlConnection(connectionString);
            con.Open();
            string query = "delete from Employee where Eid=@Eid";
            SqlCommand cmd=new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Eid", emp.Eid);
            cmd.ExecuteNonQuery (); 
        }

    }
}
