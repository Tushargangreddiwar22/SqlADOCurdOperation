using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace SqlADO
{
    internal class SqlCommandADO
    {
        public static void Main(string[] args)
        {
            SqlCommandADO.Command();
            Console.ReadLine();

        }
        static void Command()
        {
             //string cs = "Data Source=LAPTOP-Q9ETUNPN\\SQLEXPRESS03;Initial Catalog=ado_db;Integrated Security=true;";
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                string q = "Select * From Employee";
                SqlCommand cmd = new SqlCommand(q, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while(dr.Read())
                {
                    Console.WriteLine("EMP ID: " + dr["EmpID"] + "Name: " + dr["EmpName"]);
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
