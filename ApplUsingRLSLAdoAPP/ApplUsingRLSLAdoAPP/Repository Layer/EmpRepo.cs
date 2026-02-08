using ApplUsingRLSLAdoAPP.Models;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace ApplUsingRLSLAdoAPP.Repository_Layer
{
    public class EmpRepo : IEmpRepo
    {
        string constr = ConfigurationManager
                        .ConnectionStrings["DBCSL"].ConnectionString;

        public void Insert(Employee emp)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                string query = @"INSERT INTO Employee
                                (Ename, Salary, DA, HRA, TSalary)
                                VALUES
                                (@Ename, @Salary, @DA, @HRA, @TSalary)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Ename", emp.Ename);
                    cmd.Parameters.AddWithValue("@Salary", emp.Salary);
                    cmd.Parameters.AddWithValue("@DA", emp.DA);
                    cmd.Parameters.AddWithValue("@HRA", emp.HRA);
                    cmd.Parameters.AddWithValue("@TSalary", emp.TSalary);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Employee emp)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                string query = @"UPDATE Employee SET
                                 Ename=@Ename, Salary=@Salary,
                                 DA=@DA, HRA=@HRA, TSalary=@TSalary
                                 WHERE Eid=@Eid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Eid", emp.Eid);
                    cmd.Parameters.AddWithValue("@Ename", emp.Ename);
                    cmd.Parameters.AddWithValue("@Salary", emp.Salary);
                    cmd.Parameters.AddWithValue("@DA", emp.DA);
                    cmd.Parameters.AddWithValue("@HRA", emp.HRA);
                    cmd.Parameters.AddWithValue("@TSalary", emp.TSalary);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd =
                    new SqlCommand("DELETE FROM Employee WHERE Eid=@Eid", con))
                {
                    cmd.Parameters.AddWithValue("@Eid", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Employee GetById(int id)
        {
            Employee emp = null;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd =
                    new SqlCommand("SELECT * FROM Employee WHERE Eid=@Eid", con))
                {
                    cmd.Parameters.AddWithValue("@Eid", id);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        emp = new Employee
                        {
                            Eid = (int)reader["Eid"],
                            Ename = reader["Ename"].ToString(),
                            Salary = (decimal)reader["Salary"],
                            DA = (decimal)reader["DA"],
                            HRA = (decimal)reader["HRA"],
                            TSalary = (decimal)reader["TSalary"]
                        };
                    }
                }
            }
            return emp;
        }

        public List<Employee> GetAll()
        {
            List<Employee> list = new List<Employee>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd =
                    new SqlCommand("SELECT * FROM Employee", con))
                {
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new Employee
                        {
                            Eid = (int)dr["Eid"],
                            Ename = dr["Ename"].ToString(),
                            Salary = (decimal)dr["Salary"],
                            DA = (decimal)dr["DA"],
                            HRA = (decimal)dr["HRA"],
                            TSalary = (decimal)dr["TSalary"]
                        });
                    }
                }
            }
            return list;
        }
    }
}
