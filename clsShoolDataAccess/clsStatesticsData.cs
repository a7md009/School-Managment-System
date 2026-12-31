using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsShoolDataAccess
{
    public  class clsStatesticsData
    {
        public static int GetTotalNumberOfStudents()
        {
            int total = 0;
            string query = "SELECT TotalNumOfStudent = COUNT(StudentID) FROM Students";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        total = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    // ممكن تسجل الخطأ أو تعرضه حسب الحاجة
                    Console.WriteLine(ex.Message);
                }
            }

            return total;
        }

        public static int GetTotalNumberOfTeachers()
        {
            int total = 0;
            string query = "Select TotalNumOfTeacher = Count(TeacherID) from Teachers";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        total = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    // ممكن تسجل الخطأ أو تعرضه حسب الحاجة
                    Console.WriteLine(ex.Message);
                }
            }

            return total;
        }

        public static int GetTotalNumberOfSubjects()
        {
            int total = 0;
            string query = "Select TotalNumOfSubjects = Count(SubjectID) from Subjects";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        total = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    // ممكن تسجل الخطأ أو تعرضه حسب الحاجة
                    Console.WriteLine(ex.Message);
                }
            }

            return total;
        }

        public static int GetTotalSumOfSalaries()
        {
            int total = 0;
            string query = "Select TotalNumOfSalaries = Sum(Salary) from Teachers";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        total = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    // ممكن تسجل الخطأ أو تعرضه حسب الحاجة
                    Console.WriteLine(ex.Message);
                }
            }

            return total;
        }

    }
}
