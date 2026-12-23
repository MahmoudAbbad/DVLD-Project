using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer.Tests
{
    public class clsManageTestTypes
    {
        public static DataTable GetTestTypes()
        {
            string query = "SELECT [TestTypeID] AS [ID],[TestTypeTitle] AS [Title],[TestTypeDescription] AS [Description],[TestTypeFees] AS [Fees]  FROM [DVLD].[dbo].[TestTypes]";

            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }

            return dt;
        }

        public static bool UpdateTestType(int testTypeID, string title, string description, decimal fees)
        {
            string query = "UPDATE [DVLD].[dbo].[TestTypes] SET [TestTypeTitle] = @Title, [TestTypeDescription] = @Description, [TestTypeFees] = @Fees WHERE [TestTypeID] = @TestTypeID";
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestTypeID", testTypeID);
                        command.Parameters.AddWithValue("@Title", title);
                        command.Parameters.AddWithValue("@Description", description);
                        command.Parameters.AddWithValue("@Fees", fees);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }
    }
}
