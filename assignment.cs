using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace ConsoleApp2
{
    internal class DisconnectedAssignment
    {
        private DataSet ds = new DataSet();
        private DataTable dtEmp, dtDept;

        public void LoadData()
        {
            string connectionString = "Server=WKSBAN37KELTR02; Database=CONTACTMGDB; Integrated Security=true;";


            using (SqlConnection con = new SqlConnection(connectionString))
            {
                

                
                SqlDataAdapter daEmp = new SqlDataAdapter(
                    "SELECT employee_id, employee_name, job_title, salary, date_of_join, department_id FROM Employee", con);
                dtEmp = new DataTable("Employee");
                daEmp.Fill(dtEmp);

                SqlDataAdapter daDept = new SqlDataAdapter(
                    "SELECT department_id, department_name FROM Department", con);
                dtDept = new DataTable("Department");
                daDept.Fill(dtDept);

                
                ds.Tables.Add(dtEmp);
                ds.Tables.Add(dtDept);
            }
        }

        public void DisplayAllRecords()
        {
            Console.WriteLine("=== Employee Table ===");
            foreach (DataRow row in dtEmp.Rows)
            {
                Console.WriteLine($"{row["employee_id"]}, {row["employee_name"]}, {row["job_title"]}, {row["salary"]}, {row["date_of_join"]}, {row["department_id"]}");
            }

            Console.WriteLine("\n=== Department Table ===");
            foreach (DataRow row in dtDept.Rows)
            {
                Console.WriteLine($"{row["department_id"]}, {row["department_name"]}");
            }
        }

        public void FilterEmployees()
        {
            DataView dv = new DataView(dtEmp)
            {
                RowFilter = "salary > 60000 AND department_id = 2",
                Sort = "salary DESC"
            };

            Console.WriteLine("\n=== Filtered Employees (Salary > 60000, Dept = IT) ===");
            foreach (DataRowView row in dv)
            {
                Console.WriteLine($"{row["employee_id"]}, {row["employee_name"]}, {row["job_title"]}, {row["salary"]}, {row["department_id"]}");
            }
        }

        public void ShowTableCount()
        {
            Console.WriteLine($"\nTotal number of tables in dataset: {ds.Tables.Count}");
        }

       
        
    }

}
