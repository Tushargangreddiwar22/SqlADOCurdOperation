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
    internal class Update
    {
        public static void Main(string[] args)
        {
            Update.UpdateADO();
            Console.ReadLine();
        }
        static void UpdateADO()
        {
            string cs = "Data Source=LAPTOP-Q9ETUNPN\\SQLEXPRESS03;Initial Catalog=ado_db;Integrated Security=true;";
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(cs))
                {
                    Console.Write("ID: ");
                    string id = Console.ReadLine();
                    Console.Write("Enter Full Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Gender:");
                    string gender = Console.ReadLine();
                    Console.Write("Age:");
                    string age = Console.ReadLine();
                    Console.Write("Department:");
                    string department = Console.ReadLine();
                    Console.Write("Salary:");
                    string salary = Console.ReadLine();
                    Console.Write("City:");
                    string city = Console.ReadLine();
                    string query = "Update Employee set EmpName= @name,Gender=@gender,Age=@age,Department=@department,Salary=@salary,city=@city where EmpId=@id";
                    
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.Parameters.AddWithValue("@department", department);
                    cmd.Parameters.AddWithValue("@salary", salary);
                    cmd.Parameters.AddWithValue("@city", city);
                    con.Open();
                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        Console.WriteLine("Data has been Inserted Successfully");
                    }
                    else
                    {
                        Console.WriteLine("Data INsertion Failed.....");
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
