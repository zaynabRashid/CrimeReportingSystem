using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class AssignmentRepository
    {
        DatabaseConnection db = new DatabaseConnection();

        // ADD ASSIGNMENT
        public void AddAssignment(
            Assignment assignment)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"INSERT INTO Assignments
        (
            CaseID,
            OfficerID,
            AssignedBy,
            AssignedDate
        )
        VALUES
        (
            @CaseID,
            @OfficerID,
            @AssignedBy,
            GETDATE()
        )";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters
                    .AddWithValue(
                    "@CaseID",
                    assignment.CaseID);

                cmd.Parameters
                    .AddWithValue(
                    "@OfficerID",
                    assignment.OfficerID);

                cmd.Parameters
                    .AddWithValue(
                    "@AssignedBy",
                    assignment.AssignedByAdminID);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // GET ALL ASSIGNMENTS
        public List<Assignment> GetAllAssignments()
        {
            List<Assignment> assignments =
                new List<Assignment>();

            using (SqlConnection con = db.GetConnection())
            {
                try
                {
                    string query =
                        "SELECT * FROM Assignments";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Assignment assignment =
                            new Assignment()
                            {
                                AssignmentID =
                                Convert.ToInt32(
                                    reader["AssignmentID"]),

                                CaseID =
                                Convert.ToInt32(
                                    reader["CaseID"]),

                                OfficerID =
                                Convert.ToInt32(
                                    reader["OfficerID"]),

                                AssignedByAdminID =
                                Convert.ToInt32(
                                    reader["AssignedByAdminID"]),

                                AssignedDate =
                                Convert.ToDateTime(
                                    reader["AssignedDate"])
                            };

                        assignments.Add(assignment);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return assignments;
        }

        // GET ASSIGNMENT BY ID
        public Assignment GetAssignmentById(
            int assignmentId)
        {
            Assignment assignment = null;

            using (SqlConnection con = db.GetConnection())
            {
                try
                {
                    string query =
                    @"SELECT * FROM Assignments
                      WHERE AssignmentID=@AssignmentID";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@AssignmentID",
                        assignmentId);

                    con.Open();

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        assignment = new Assignment()
                        {
                            AssignmentID =
                            Convert.ToInt32(
                                reader["AssignmentID"]),

                            CaseID =
                            Convert.ToInt32(
                                reader["CaseID"]),

                            OfficerID =
                            Convert.ToInt32(
                                reader["OfficerID"]),

                            AssignedByAdminID =
                            Convert.ToInt32(
                                reader["AssignedByAdminID"]),

                            AssignedDate =
                            Convert.ToDateTime(
                                reader["AssignedDate"])
                        };
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return assignment;
        }

        // DELETE ASSIGNMENT
        public void DeleteAssignment(
            int assignmentId)
        {
            using (SqlConnection con = db.GetConnection())
            {
                try
                {
                    string query =
                    @"DELETE FROM Assignments
                      WHERE AssignmentID=@AssignmentID";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@AssignmentID",
                        assignmentId);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    Console.WriteLine(
                        "Assignment Deleted Successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
