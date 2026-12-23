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
    }
}
