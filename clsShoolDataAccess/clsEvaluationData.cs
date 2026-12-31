using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsShoolDataAccess
{
    public class clsEvaluationData
    {
        public static DataTable GetAllEvaluations()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT    " +
                "     Evaluation.EvaluationID, Students.StudentName, Subjects.SubjectName, Evaluation.Score" +
                "     FROM       " +
                "     Students INNER JOIN           " +
                "     Evaluation ON Students.studentID = Evaluation.StudentID INNER JOIN         " +
                "     Subjects ON Evaluation.SubjectID = Subjects.SubjectID";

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

        public static int AddNewEvaluation(int StudentID, int SubjectID, int Score)
        {
            //this function will return the new task id if succeeded and -1 if not.
            int EvaluationID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"INSERT INTO Evaluation
                                                   (
                                                    StudentID
                                                   ,SubjectID
                                                   ,Score
                                            	   )
                                             VALUES
                                                   (
                                                    @StudentID
                                                   ,@SubjectID
                                                   ,@Score
                                            	   );
                                       SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", StudentID);
            command.Parameters.AddWithValue("@SubjectID", SubjectID);
            command.Parameters.AddWithValue("@Score", Score);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    EvaluationID = insertedID;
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

            return EvaluationID;
        }

        public static bool UpdateEvaluation(int EvaluationID, int StudentID, int SubjectID, int Score)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Evaluation
                             SET 
                                StudentID = StudentID
                                ,SubjectID = SubjectID
                                ,Score = Score
                                 WHERE EvaluationID = @EvaluationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EvaluationID", EvaluationID);
            command.Parameters.AddWithValue("@StudentID", StudentID);
            command.Parameters.AddWithValue("@SubjectID", SubjectID);
            command.Parameters.AddWithValue("@Score", Score);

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

        public static bool DeleteEvaluation(int EvaluationID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Evaluation
                             WHERE EvaluationID = @EvaluationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EvaluationID", EvaluationID);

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

        public static bool GetEvaluationInfoByID(int EvaluationID, ref int StudentID, ref int SubjectID, ref int Score)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Evaluation where EvaluationID = @EvaluationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EvaluationID", EvaluationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    EvaluationID = (int)reader["EvaluationID"];
                    StudentID = (int)reader["StudentID"];
                    SubjectID = (int)reader["SubjectID"];
                    Score = (int)reader["Score"];
                    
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
