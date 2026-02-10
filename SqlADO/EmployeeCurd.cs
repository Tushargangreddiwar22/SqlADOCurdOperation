using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlADO
{
    internal class EmployeeCurd
    {
        static string cs = "Data Source=LAPTOP-Q9ETUNPN\\SQLEXPRESS03;Initial Catalog=ado_db;Integrated Security=true;";

        public static void Main(string[] args)
        {
            while (true)
            {

                Console.WriteLine("====Employee Management System====");
                Console.WriteLine("1.Insert Employee");
                Console.WriteLine("2.View Employee");
                Console.WriteLine("3.Update Employee");
                Console.WriteLine("4.Delete Employee");
                Console.WriteLine("5.Exit Enviroment");

                Console.WriteLine();
                Console.WriteLine("Enter Your Choice");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Insert();
                        break;
                    case 2:
                        View();
                        break;
                    case 3:
                        Update();
                        break;
                    case 4:
                        Delete();
                        break;

                    default:
                        Console.WriteLine("Choice Vailed Number...");
                        break;
                }
            }
        }

        //==================Insert Section ================
        static void Insert()
        {
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(cs))
                {
                    Console.Write("Enter full name:");
                    string name = Console.ReadLine();
                    Console.Write("Gender:");
                    string gender = Console.ReadLine();
                    Console.Write("Age:");
                    int age = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Salary:");
                    decimal salary = Convert.ToDecimal(Console.ReadLine());
                    Console.Write("Department:");
                    string department = Console.ReadLine();
                    Console.Write("City:");
                    string city = Console.ReadLine();
                    string query = "Insert Into Employee values (@name,@gender,@age,@department,@salary,@city)";
                    SqlCommand cmd = new SqlCommand(query, con);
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
                        Console.WriteLine("Data has been Inserted Sucessfully");
                    }
                    else
                    {
                        Console.WriteLine("Insertion Failed.....");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        //===============View=====================
        static void View()
        {
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(cs))
                {
                    con.Open();
                    string query = "Select * from Employee";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        Console.WriteLine("Employee Id:" + dr["EmpId"] + " " + "Employee Name:" + dr["EmpName"] + " " + "Gender: " + dr["Gender"] + " " + "Department:" + dr["Department"] + " " + "Salary:" + dr["Salary"] + " " + "City:" + dr["City"]);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        //==============Update===================

        static void Update()
        {
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(cs))
                {
                    Console.Write("Employee ID:");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter full name:");
                    string name = Console.ReadLine();
                    Console.Write("Gender:");
                    string gender = Console.ReadLine();
                    Console.Write("Age:");
                    int age = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Salary:");
                    decimal salary = Convert.ToDecimal(Console.ReadLine());
                    Console.Write("Department:");
                    string department = Console.ReadLine();
                    Console.Write("City:");
                    string city = Console.ReadLine();
                    string query = "Update Employee set EmpName=@name,Gender=@gender,Age=@age,Department=@department,Salary=@salary,City=@city where EmpId=@id";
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
                        Console.WriteLine("Data has been Updated Sucessfully");
                    }
                    else
                    {
                        Console.WriteLine("Insertion Failed.....");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        //==============Delete Section===========
        static void Delete()
        {
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(cs))
                {
                    Console.Write("Employee ID:");
                    int id = Convert.ToInt32(Console.ReadLine());
                    string query = "Delete From Employee where EmpId=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        Console.WriteLine("Data Deleted Sucessfully");
                    }
                    else
                    {
                        Console.WriteLine("Failed......");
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
