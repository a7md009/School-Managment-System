using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsShoolDataAccess
{
    public class clsSubjectData
    {
        public static DataTable GetAllSubjects()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT      " +
                "  Subjects.SubjectID," +
                " Subjects.SubjectName, " +
                "Subjects.Date," +
                " Teachers.TeacherName\r\n" +
                "FROM          " +
                "  Subjects INNER JOIN\r\n             " +
                "  Teachers ON Subjects.TeacherID = Teachers.TeacherID";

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

        public static int AddNewSubject(string SubjectName, DateTime Date, int TeacherID)
        {
            //this function will return the new task id if succeeded and -1 if not.
            int SubjectID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"INSERT INTO Subjects
                                                 (		 
                                                  SubjectName
                                                 ,Date
                                                 ,TeacherID
                                          	     )
                                           VALUES
                                                 (
                                                  @SubjectName
                                                 ,@Date
                                                 ,@TeacherID
                                          	     );
                                       SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubjectName", SubjectName);
            command.Parameters.AddWithValue("@Date", Date);
            command.Parameters.AddWithValue("@TeacherID", TeacherID);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    SubjectID = insertedID;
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

            return SubjectID;
        }

        public static bool UpdateSubject(int SubjectID, string SubjectName, DateTime Date, int TeacherID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Subjects
                            SET
                                SubjectName = @SubjectName
                               ,Date = @Date
                               ,TeacherID = @TeacherID
                           WHERE SubjectID = @SubjectID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubjectID", SubjectID);
            command.Parameters.AddWithValue("@SubjectName", SubjectName);
            command.Parameters.AddWithValue("@Date", Date);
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

        public static bool DeleteSubject(int SubjectID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Subjects
                        WHERE SubjectID = @SubjectID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubjectID", SubjectID);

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

        public static bool GetSubjectInfoByID(int SubjectID, ref string SubjectName, ref DateTime Date, 
            ref int TeacherID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Subjects where SubjectID = @SubjectID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubjectID", SubjectID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    SubjectName = (string)reader["SubjectName"];
                    Date = (DateTime)reader["Date"];
                    TeacherID = (int)reader["TeacherID"];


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

        public static DataTable GetAllSubjectsName()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select SubjectName from Subjects";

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

        public static bool GetSubjectInfoBySubjectname(string Subjectname, ref int SubjectID, ref DateTime Date,
            ref int TeacherID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Subjects where Subjectname = @Subjectname";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Subjectname", Subjectname);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    SubjectID = (int)reader["SubjectID"];
                    Date = (DateTime)reader["Date"];
                    TeacherID = (int)reader["TeacherID"];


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
