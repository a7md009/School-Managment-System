using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsShoolDataAccess
{
    public class clsTeacherData
    {
        public static DataTable GetAllteacherInfo()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT      " +
                "  Teachers.TeacherID, " +
                "Teachers.TeacherName, " +
                "Teachers.Address," +
                " Teachers.PhoneNumber," +
                " Sex.SexType, " +
                "Teachers.DateOfBirth," +
                " Teachers.Gmail," +
                " Teachers.Degree\r\n" +
                "FROM           " +
                " Teachers " +
                "INNER JOIN\r\n   " +
                " Sex ON Teachers.SexID = Sex.SexID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }


        public static int AddNewTeacher(string TeacherName, string Address, int PhoneNumber, int SexID, 
            DateTime DateOfBirth, string Gmail,string Degree, int Salary, int AmountOfAllocation, int TotalSalary)
        {
            //this function will return the new task id if succeeded and -1 if not.
            int TeacherID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"INSERT INTO  Teachers
                                                   (
                                            	    TeacherName
                                                   ,Address
                                                   ,PhoneNumber
                                                   ,SexID
                                                   ,DateOfBirth
                                                   ,Gmail
                                                   ,Degree
                                                   ,Salary
                                                   ,AmountOfAllocation
                                                   ,TotalSalary
                                            	   )
                                             VALUES
                                                   (
                                            	    @TeacherName
                                                   ,@Address
                                                   ,@PhoneNumber
                                                   ,@SexID
                                                   ,@DateOfBirth
                                                   ,@Gmail
                                                   ,@Degree
                                                   ,@Salary
                                                   ,@AmountOfAllocation
                                                   ,@TotalSalary
                                            	   );
                                     SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherName", TeacherName);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            command.Parameters.AddWithValue("@SexID", SexID);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gmail", Gmail);
            command.Parameters.AddWithValue("@Degree", Degree);
            command.Parameters.AddWithValue("@Salary", Salary);
            command.Parameters.AddWithValue("@TotalSalary", TotalSalary);
            command.Parameters.AddWithValue("@AmountOfAllocation", AmountOfAllocation);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TeacherID = insertedID;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return TeacherID;
        }

        public static bool UpdateTeacher(int TeacherID, string TeacherName, string Address, int PhoneNumber, int SexID,
            DateTime DateOfBirth, string Gmail, string Degree, int Salary, int AmountOfAllocation, int TotalSalary)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Teachers
                             SET 
                                 TeacherName = @TeacherName,
                                 Address = @Address,
                                 PhoneNumber = @PhoneNumber,
                                 SexID = @SexID,
                                 DateOfBirth = @DateOfBirth,
                                 Gmail = @Gmail,
                                 Degree = @Degree,
                                 Salary = @Salary,
                                 AmountOfAllocation = @AmountOfAllocation,
                                 TotalSalary = @TotalSalary
                             WHERE TeacherID = @TeacherID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);
            command.Parameters.AddWithValue("@TeacherName", TeacherName);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            command.Parameters.AddWithValue("@SexID", SexID);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gmail", Gmail);
            command.Parameters.AddWithValue("@Degree", Degree);
            command.Parameters.AddWithValue("@Salary", Salary);
            command.Parameters.AddWithValue("@AmountOfAllocation", AmountOfAllocation);
            command.Parameters.AddWithValue("@TotalSalary", TotalSalary);


            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }


        public static bool DeleteTeacher(int TeacherID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Teachers
                       WHERE TeacherID = @TeacherID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);

            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }

        public static bool GetTeacherInfoByID(int TeacherID, ref string TeacherName, ref string Address, ref int PhoneNumber
            , ref int SexID, ref DateTime DateOfBirth, ref string Gmail, ref string Degree, ref int Salary, ref int AmountOfAllocation, ref int TotalSalary)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Teachers where TeacherID = @TeacherID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    TeacherName = (string)reader["TeacherName"];
                    Address = (string)reader["Address"];
                    Gmail = (string)reader["Gmail"];
                    Degree = (string)reader["Degree"];
                    PhoneNumber = (int)reader["PhoneNumber"];
                    SexID = (int)reader["SexID"];
                    Salary = (int)reader["Salary"];
                    AmountOfAllocation = (int)reader["AmountOfAllocation"];
                    TotalSalary = (int)reader["TotalSalary"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                   

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static DataTable GetAllteachersName()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select TeacherName from Teachers";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static bool GetTeacherInfoByName(string TeacherName, ref int TeacherID, ref string Address, ref int PhoneNumber
            , ref int SexID, ref DateTime DateOfBirth, ref string Gmail, ref string Degree, ref int Salary, ref int AmountOfAllocation, ref int TotalSalary)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Teachers where TeacherName = @TeacherName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherName", TeacherName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    TeacherID = (int)reader["TeacherID"];
                    Address = (string)reader["Address"];
                    Gmail = (string)reader["Gmail"];
                    Degree = (string)reader["Degree"];
                    PhoneNumber = (int)reader["PhoneNumber"];
                    SexID = (int)reader["SexID"];
                    Salary = (int)reader["Salary"];
                    AmountOfAllocation = (int)reader["AmountOfAllocation"];
                    TotalSalary = (int)reader["TotalSalary"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];


                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static DataTable GetAllteacherSalaries()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT TeacherID, TeacherName, Salary, AmountOfAllocation, TotalSalary FROM Teachers";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }


        public static bool UpdateTeacherSalaries(int TeacherID, int Salary, int AmountOfAllocation, int TotalSalary)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Teachers
                             SET 
                                 Salary = @Salary,
                                 AmountOfAllocation = @AmountOfAllocation,
                                 TotalSalary = @TotalSalary
                             WHERE TeacherID = @TeacherID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);
            command.Parameters.AddWithValue("@Salary", Salary);
            command.Parameters.AddWithValue("@AmountOfAllocation", AmountOfAllocation);
            command.Parameters.AddWithValue("@TotalSalary", TotalSalary);


            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }
    }
}
