using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class ReportRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // TOTAL COUNT
        public int GetCount(
            string tableName)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                    $"SELECT COUNT(*) FROM {tableName}";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                con.Open();

                return (int)
                    cmd.ExecuteScalar();
            }
        }

        // COMPLAINT STATUS COUNT
        public int GetComplaintStatusCount(
            string status)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT COUNT(*)
                  FROM Complaints
                  WHERE Status=@Status";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    status);

                con.Open();

                return (int)
                    cmd.ExecuteScalar();
            }
        }

        // CASE STATUS COUNT
        public int GetCaseStatusCount(
            string status)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT COUNT(*)
                  FROM Cases
                  WHERE CaseStatus=@Status";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    status);

                con.Open();

                return (int)
                    cmd.ExecuteScalar();
            }
        }

        // ROLE COUNT
        public int GetRoleCount(
            int roleId)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT COUNT(*)
                  FROM Users
                  WHERE RoleID=@RoleID";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@RoleID",
                    roleId);

                con.Open();

                return (int)
                    cmd.ExecuteScalar();
            }
        }
    }
}
