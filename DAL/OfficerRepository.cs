using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class OfficerRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // GET ALL OFFICERS
        public List<Officer> GetAll()
        {
            List<Officer> officers =
                new List<Officer>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT *
                  FROM Officers o
                  INNER JOIN Users u
                  ON o.UserID=u.UserID";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    Officer officer =
                        new Officer();

                    officer.OfficerID =
                        (int)reader["OfficerID"];

                    officer.FullName =
                        reader["FullName"]
                        .ToString();

                    officer.RankName =
                        reader["RankName"]
                        .ToString();

                    officer.AvailabilityStatus =
                        reader["AvailabilityStatus"]
                        .ToString();

                    officers.Add(officer);
                }
            }

            return officers;
        }

        // GET AVAILABLE OFFICERS
        public List<Officer>
        GetAvailableOfficers()
        {
            List<Officer> officers =
                new List<Officer>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT *
                  FROM Officers o
                  INNER JOIN Users u
                  ON o.UserID=u.UserID
                  WHERE AvailabilityStatus=
                  'Available'";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    Officer officer =
                        new Officer();

                    officer.OfficerID =
                        (int)reader["OfficerID"];

                    officer.FullName =
                        reader["FullName"]
                        .ToString();

                    officer.RankName =
                        reader["RankName"]
                        .ToString();

                    officer.AvailabilityStatus =
                        reader["AvailabilityStatus"]
                        .ToString();

                    officers.Add(officer);
                }
            }

            return officers;
        }

        //GET OFFICER BY USER ID
        public Officer GetOfficerByUserID(
    int userID)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT *
          FROM Officers
          WHERE UserID=@UserID";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@UserID",
                    userID);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    Officer officer =
                        new Officer();

                    officer.OfficerID =
                        Convert.ToInt32(
                            reader["OfficerID"]);

                    officer.UserID =
                        Convert.ToInt32(
                            reader["UserID"]);

                    return officer;
                }
            }

            return null;
        }

        // ===================================
        // ADD OFFICER
        // ===================================

        public void AddOfficer(Officer officer)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        INSERT INTO Officers
        (
            UserID,
            BadgeNumber,
            DepartmentID,
            RankName,
            AvailabilityStatus
        )
        VALUES
        (
            @UserID,
            @BadgeNumber,
            @DepartmentID,
            @RankName,
            @AvailabilityStatus
        )";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@UserID",
                    officer.UserID);

                cmd.Parameters.AddWithValue(
                    "@BadgeNumber",
                    officer.BadgeNumber);

                cmd.Parameters.AddWithValue(
                    "@DepartmentID",
                    officer.DepartmentID);

                cmd.Parameters.AddWithValue(
                    "@RankName",
                    officer.RankName);

                cmd.Parameters.AddWithValue(
                    "@AvailabilityStatus",
                    officer.AvailabilityStatus);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
    }
}