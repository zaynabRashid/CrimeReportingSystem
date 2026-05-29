using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class RecentAlertRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        public List<RecentAlert>
            GetRecentAlerts()
        {
            List<RecentAlert>
                alerts =
                new List<RecentAlert>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT TOP 5
                    Title,
                    PriorityLevel,
                    CreatedAt,
                    Status
                  FROM Complaints
                  ORDER BY CreatedAt DESC";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    alerts.Add(
                    new RecentAlert
                    {
                        Title =
                        reader["Title"]
                        .ToString(),

                        Type =
                        reader["PriorityLevel"]
                        .ToString(),

                        Date =
                        (System.DateTime)
                        reader["CreatedAt"],

                        Status =
                        reader["Status"]
                        .ToString()
                    });
                }
            }

            return alerts;
        }
    }
}
