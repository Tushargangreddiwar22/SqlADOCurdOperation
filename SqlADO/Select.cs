using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Configuration;

namespace SqlADO
{
    internal class Select

    {
        public static void Main(string[] args)
        {
            Select.SeletADO();
            Console.ReadLine();
        }
        // Fix: Change from property-like declaration to a method declaration
        static void SeletADO()
        {
            string cs = "Data Source=LAPTOP-Q9ETUNPN\\SQLEXPRESS03;Initial Catalog=ado_db;Integrated Security=true;";
            SqlConnection con = null;
            try
            {
                using(con = new SqlConnection(cs))
                {
                    con.Open();
                    string query = "Select * From Employee";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while(dr.Read())
                    {
                        Console.WriteLine("Emp ID:" + dr["EmpId"]+" "+ "Employee Name:" + dr["EmpName"]+" "+"Gender:" + dr["Gender"]+" "+"Age:" + dr["Age"] +" "+ "Departmet:" + dr["Department"] +" "+ "City:" + dr["City"] + "Salary:" + dr["Salary"]);
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
