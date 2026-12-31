using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsShoolDataAccess
{
    public class clsSchoolExpensesData
    {
        public static DataTable GetAllSchoolExpenses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from SchoolExpenses";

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

        public static int AddNewSchoolExpenses(string Type, int Fees, string Notes)
        {
            //this function will return the new task id if succeeded and -1 if not.
            int SchoolExpensesID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"INSERT INTO SchoolExpenses
                                                      (
                                                       Type
                                                      ,Fees
                                                      ,Notes
                                               	      )
                                                VALUES
                                                      (
                                                       @Type
                                                      ,@Fees
                                                      ,@Notes
                                               	      );
                                       SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Type", Type);
            command.Parameters.AddWithValue("@Fees", Fees);
            command.Parameters.AddWithValue("@Notes", Notes);

           
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    SchoolExpensesID = insertedID;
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

            return SchoolExpensesID;
        }

        public static bool UpdateSchoolExpenses(int SchoolExpensesID, string Type, int Fees, string Notes)
        { 
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE SchoolExpenses
                                   SET Type = @Type
                                      ,Fees = @Fees
                                      ,Notes = @Notes
                              WHERE SchoolExpensesID = @SchoolExpensesID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SchoolExpensesID", SchoolExpensesID);
            command.Parameters.AddWithValue("@Type", Type);
            command.Parameters.AddWithValue("@Fees", Fees);
            command.Parameters.AddWithValue("@Notes", Notes);
            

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

        public static bool DeleteSchoolExpenses(int SchoolExpensesID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM SchoolExpenses
                      WHERE SchoolExpensesID = @SchoolExpensesID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SchoolExpensesID", SchoolExpensesID);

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

        public static bool GetSchoolExpensesInfoByID(int SchoolExpensesID, ref string Type, ref int Fees, ref string Notes)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from SchoolExpenses where SchoolExpensesID = @SchoolExpensesID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SchoolExpensesID", SchoolExpensesID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    Type = (string)reader["Type"];
                    Fees = (int)reader["Fees"];
                    Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : string.Empty;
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
