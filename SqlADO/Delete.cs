using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlADO
{
    internal class Delete
    {
        public static void Main(string[] args)
        {
            Delete.DeleteADO();
            Console.ReadLine();

        }
        static void DeleteADO()
        {
            string cs = "Data Source=LAPTOP-Q9ETUNPN\\SQLEXPRESS03;Initial Catalog=ado_db;Integrated Security=true;";
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(cs))
                {
                    Console.WriteLine("Enter Emp ID: ");
                    string id = Console.ReadLine();
                    string q = "Delete From Employee where EmpId=@id";
                    SqlCommand cmd = new SqlCommand (q, con);
                    cmd.Parameters.AddWithValue ("@id", id);
                    con.Open();
                    int a = cmd.ExecuteNonQuery();
                    if(a>0)
                    {
                        Console.WriteLine("Data has been deleted sucessfully");
                    }
                    else
                    {
                        Console.WriteLine("failded.....");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
