using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace clsShoolDataAccess
{
    public class clsStudentData
    {
        public static DataTable GetAllStudentsInfo()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT     " +
                "    Students.studentID, Students.StudentName, Sections.SectionName, Stage.StageName, Division.DivisionName," +
                " Sex.SexType, Students.YearOfBearth\r\n" +
                "FROM         " +
                "   Students INNER JOIN\r\n           " +
                "              Sex ON Students.SexID = Sex.SexID" +
                " INNER JOIN\r\n               " +
                "          Sections ON Students.SectionID = Sections.SectionID" +
                " INNER JOIN\r\n                 " +
                "        Division ON Students.DivisionID = Division.DivisionID " +
                "INNER JOIN\r\n                     " +
                "    Stage ON Students.StageID = Stage.StageID";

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

        public static int AddNewStudent(string StudentName, int SexID, DateTime YearOfBearth,
            int SectionID, int StageID, int DivisionID, int Payment1, int Payment2, int PaymentInfoID)
        {
            //this function will return the new Student id if succeeded and -1 if not.
            int StudentID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"INSERT INTO Students
                                                 (
                                            	   StudentName
                                                   ,SexID
                                                   ,YearOfBearth
                                                   ,SectionID
                                                   ,StageID
                                                   ,DivisionID
                                                   ,Payment1
                                                   ,Payment2
                                                   ,PaymentInfoID)

                                             VALUES
                                                   (
                                                    @StudentName
                                                   ,@SexID
                                                   ,@YearOfBearth
                                                   ,@SectionID
                                                   ,@StageID
                                                   ,@DivisionID
                                                   ,@Payment1
                                                   ,@Payment2
                                                   ,@PaymentInfoID);

                                                  SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentName", StudentName);
            command.Parameters.AddWithValue("@SexID", SexID);
            command.Parameters.AddWithValue("@YearOfBearth", YearOfBearth);
            command.Parameters.AddWithValue("@SectionID", SectionID);
            command.Parameters.AddWithValue("@StageID", StageID);
            command.Parameters.AddWithValue("@DivisionID", DivisionID);
            command.Parameters.AddWithValue("@Payment1", Payment1);
            command.Parameters.AddWithValue("@Payment2", Payment2);
            command.Parameters.AddWithValue("@PaymentInfoID", PaymentInfoID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    StudentID = insertedID;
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

            return StudentID;
        }

        public static bool UpdateStudentInfo(int StudentID, string StudentName, int SexID, DateTime YearOfBearth, 
            int SectionID, int StageID, int DivisionID, int Payment1, int Payment2, int PaymentInfoID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Students
                                  SET 
                                     StudentName = @StudentName
                                     ,SexID = @SexID
                                     ,YearOfBearth = @YearOfBearth
                                     ,SectionID = @SectionID
                                     ,StageID = @StageID
                                     ,DivisionID = @DivisionID       
                                     ,Payment1 = @Payment1
                                     ,Payment2 = @Payment2
                                     ,PaymentInfoID = @PaymentInfoID
                                   WHERE studentID = @StudentID";
                           
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@studentID", StudentID);
            command.Parameters.AddWithValue("@StudentName", StudentName);
            command.Parameters.AddWithValue("@SexID", SexID);
            command.Parameters.AddWithValue("@YearOfBearth", YearOfBearth);
            command.Parameters.AddWithValue("@SectionID", SectionID);
            command.Parameters.AddWithValue("@StageID", StageID);
            command.Parameters.AddWithValue("@DivisionID", DivisionID);
            command.Parameters.AddWithValue("@Payment1", Payment1);
            command.Parameters.AddWithValue("@Payment2", Payment2);
            command.Parameters.AddWithValue("@PaymentInfoID", PaymentInfoID);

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

        public static bool DeleteStudent(int StudentID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Students
                      WHERE studentID = @StudentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", StudentID);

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

        public static bool GetStudentInfoByID(int StudentID, ref string StudentName, ref int SexID, ref DateTime YearOfBearth, ref int SectionID, 
           ref int StageID, ref int DivisionID, ref int Payment1, ref int Payment2, ref int PaymentInfoID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select * from Students WHERE studentID = @StudentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", StudentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    StudentName = (string)reader["StudentName"];
                    SexID = (int)reader["SexID"];
                    YearOfBearth = (DateTime)reader["YearOfBearth"];
                    SectionID = (int)reader["SectionID"];
                    StageID = (int)reader["StageID"];
                    DivisionID = (int)reader["DivisionID"];
                    Payment1 = (int)reader["Payment1"];
                    Payment2 = (int)reader["Payment2"];
                    PaymentInfoID = (int)reader["PaymentInfoID"];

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

        public static DataTable GetPayment1Payment2ForStudents()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                            SELECT 
                                Students.studentID,
                                Students.StudentName,
                                Students.Payment1,
                                Students.Payment2,
                                PaymentInfo.PaymentStatus
                            FROM Students
                            INNER JOIN PaymentInfo ON Students.PaymentInfoID = PaymentInfo.PaymentInfoID";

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

        public static bool UpdateStudentPaymentInfoToPaid(int studentID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"UPDATE Students
                         SET 
                             Payment1 = 0,
                             Payment2 = 0,
                             PaymentInfoID = 1
                         WHERE StudentID = @StudentID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentID", studentID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }

            return rowsAffected > 0;
        }

        public static DataTable GetAllStudentsName()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select StudentName from Students";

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

        public static bool GetStudentInfoName(string StudentName, ref int StudentID, ref int SexID, ref DateTime YearOfBearth, ref int SectionID,
           ref int StageID, ref int DivisionID, ref int Payment1, ref int Payment2, ref int PaymentInfoID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select * from Students WHERE StudentName = @StudentName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentName", StudentName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    StudentID = (int)reader["StudentID"];
                    SexID = (int)reader["SexID"];
                    YearOfBearth = (DateTime)reader["YearOfBearth"];
                    SectionID = (int)reader["SectionID"];
                    StageID = (int)reader["StageID"];
                    DivisionID = (int)reader["DivisionID"];
                    Payment1 = (int)reader["Payment1"];
                    Payment2 = (int)reader["Payment2"];
                    PaymentInfoID = (int)reader["PaymentInfoID"];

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
    }
}
