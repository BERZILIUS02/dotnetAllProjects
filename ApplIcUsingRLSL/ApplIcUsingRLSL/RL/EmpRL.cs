using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;

namespace ApplIcUsingRLSL.RL
{
    public class EmpRL
    {
        string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
      
        public int AddEmp(Models.Emp emp)
        {
            using (SqlConnection con = new SqlConnection(conStr))

            {
               
                string query = "insert into Employee(Eid, Ename, Salary, DA, Hra, Tsal) values(@Eid,@Ename,@DA,@Hra,@Tsal)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Eid", emp.Eid);
                cmd.Parameters.AddWithValue("@Ename", emp.Ename);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);
                cmd.Parameters.AddWithValue("@DA", emp.DA);
                cmd.Parameters.AddWithValue("@Hra", emp.Hra);
                cmd.Parameters.AddWithValue("@Tsal", emp.Tsal);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                return i;
            }

            }
        public int DeleteEmp(int Eid)
        {
            using (SqlConnection con = new SqlConnection(conStr))

            {
              
                string query = "delete from Employee where Eid=@Eid";

                using (SqlCommand cmd = new SqlCommand(query, con)) 
                {     cmd.Parameters.AddWithValue("@Eid", Eid); 
                      con.Open();
                    int i = cmd.ExecuteNonQuery();
                    return i;

                }
                
            }

        }

        public int UpdateEmp(Models.Emp emp)
        {
            using (SqlConnection con = new SqlConnection(conStr))

            {
               
                string query = " update employee set Ename=@Ename,Salary=@Salary,DA=@DA,Hra=@Hra,Tsal=@Tsal where Eid=@Eid";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Eid", emp.Eid);
                cmd.Parameters.AddWithValue("@Ename", emp.Ename);
                //cmd.Parameters.AddWithValue("@Salary", emp.Salary);
                //cmd.Parameters.AddWithValue("@DA", emp.DA);
                //cmd.Parameters.AddWithValue("@Hra", emp.Hra);
                //cmd.Parameters.AddWithValue("@Tsal", emp.Tsal);
                cmd.Parameters.Add("@Salary", SqlDbType.Decimal).Value = emp.Salary ?? 0m;
                cmd.Parameters.Add("@DA", SqlDbType.Decimal).Value = emp.DA ?? 0m;
                cmd.Parameters.Add("@Hra", SqlDbType.Decimal).Value = emp.Hra ?? 0m;
                cmd.Parameters.Add("@Tsal", SqlDbType.Decimal).Value = emp.Tsal ?? 0m;

                con.Open();
                int i = cmd.ExecuteNonQuery();
                return i;
            }
            

        }
        public List<Models.Emp> GetAllEmps()
        {
            List<Models.Emp> empList = new List<Models.Emp>();
            using (SqlConnection con = new SqlConnection(conStr))
            {

                string query = "select * from Employee";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Models.Emp emp = new Models.Emp();
                    emp.Eid = Convert.ToInt32(reader["Eid"]);
                    emp.Ename = reader["Ename"].ToString();
                    //emp.Salary = Convert.ToDecimal(reader["Salary"]);
                    //emp.DA = Convert.ToDecimal(reader["DA"]);
                    //emp.Hra = Convert.ToDecimal(reader["Hra"]);
                    //emp.Tsal = Convert.ToDecimal(reader["Tsal"]);
                    emp.Salary = reader["Salary"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Salary"]);
                    emp.DA     = reader["DA"]     == DBNull.Value ? 0m : Convert.ToDecimal(reader["DA"]);
                    emp.Hra    = reader["Hra"]    == DBNull.Value ? 0m : Convert.ToDecimal(reader["Hra"]);
                    emp.Tsal   = reader["Tsal"]   == DBNull.Value ? 0m : Convert.ToDecimal(reader["Tsal"]);

                    empList.Add(emp);
                }
                return empList;
            }
        }


        }
    }
