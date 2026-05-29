using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class AuditLogRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // ADD LOG
        public void AddLog(
            AuditLog log)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
@"INSERT INTO AuditLogs
(
    UserID,
    ActionType,
    ActionDescription,
    ActionDate
)
VALUES
(
    @UserID,
    @ActionType,
    @ActionDescription,
    GETDATE()
)";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters
                    .AddWithValue(
                    "@UserID",
                    log.UserID);

                cmd.Parameters
    .AddWithValue(
    "@ActionType",
    log.ActionType);
                cmd.Parameters
    .AddWithValue(
    "@ActionDescription",
    log.ActionDescription);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // GET ALL LOGS
        public List<AuditLog>
        GetAllLogs()
        {
            List<AuditLog> logs =
                new List<AuditLog>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                    "SELECT * FROM AuditLogs";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    AuditLog log =
                        new AuditLog();

                    log.LogID =
                        (int)reader["LogID"];
                    if (reader["UserID"] != DBNull.Value)
                    {
                        log.UserID =
                            Convert.ToInt32(
                                reader["UserID"]);
                    }
                    log.ActionType =
    reader["ActionType"]
    .ToString();
                    log.ActionDescription =
    reader["ActionDescription"]
    .ToString();

                    log.ActionDate =
                        (DateTime)
                        reader["ActionDate"];

                    logs.Add(log);
                }
            }

            return logs;
        }
    }
}
