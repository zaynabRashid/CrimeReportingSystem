using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class PerformanceRepository
    {
        DatabaseConnection db = new DatabaseConnection();

        // GET ALL PERFORMANCE RECORDS
        public List<OfficerPerformance>
            GetAllPerformance()
        {
            List<OfficerPerformance> performances =
                new List<OfficerPerformance>();

            using (SqlConnection con = db.GetConnection())
            {
                try
                {
                    string query =
                    "SELECT * FROM OfficerPerformance";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        OfficerPerformance performance =
                            new OfficerPerformance()
                            {
                                PerformanceID =
                                Convert.ToInt32(
                                    reader["PerformanceID"]),

                                OfficerID =
                                Convert.ToInt32(
                                    reader["OfficerID"]),

                                AverageResponseTime =
                                Convert.ToDouble(
                                    reader["AverageResponseTime"]),

                                Rating =
                                Convert.ToDouble(
                                    reader["Rating"])
                            };

                        performances.Add(performance);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return performances;
        }

        // GET PERFORMANCE BY OFFICER
        public OfficerPerformance
            GetPerformanceByOfficer(int officerId)
        {
            OfficerPerformance performance = null;

            using (SqlConnection con = db.GetConnection())
            {
                try
                {
                    string query =
                    @"SELECT * FROM OfficerPerformance
                      WHERE OfficerID=@OfficerID";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@OfficerID", officerId);

                    con.Open();

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        performance =
                            new OfficerPerformance()
                            {
                                PerformanceID =
                                Convert.ToInt32(
                                    reader["PerformanceID"]),

                                OfficerID =
                                Convert.ToInt32(
                                    reader["OfficerID"]),

                                AverageResponseTime =
                                Convert.ToDouble(
                                    reader["AverageResponseTime"]),

                                Rating =
                                Convert.ToDouble(
                                    reader["Rating"])
                            };
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return performance;
        }
    }
}
