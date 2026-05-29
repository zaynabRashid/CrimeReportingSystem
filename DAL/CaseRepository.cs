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
    public class CaseRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // =========================================
        // GET ALL CASES
        // =========================================

        public List<Case> GetAllCases()
        {
            List<Case> cases =
                new List<Case>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
            SELECT
                c.CaseID,
                c.ComplaintID,
                cp.Title,
                c.CurrentOfficerID,
                u.FullName,
                c.CaseStatus,
                c.AssignedDate,
                c.ClosedDate
            FROM Cases c

            INNER JOIN Complaints cp
                ON c.ComplaintID =
                cp.ComplaintID

            INNER JOIN Users u
                ON c.CurrentOfficerID =
                u.UserID

            ORDER BY c.CaseID
            ";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    Case singleCase =
                        new Case();

                    singleCase.CaseID =
                        Convert.ToInt32(
                            reader["CaseID"]);

                    singleCase.ComplaintID =
                        Convert.ToInt32(
                            reader["ComplaintID"]);

                    // COMPLAINT TITLE
                    singleCase.ComplaintTitle =
                        reader["Title"]
                        .ToString();

                    singleCase.CurrentOfficerID =
                        Convert.ToInt32(
                            reader["CurrentOfficerID"]);

                    // OFFICER NAME
                    singleCase.OfficerName =
                        reader["FullName"]
                        .ToString();

                    singleCase.CaseStatus =
                        reader["CaseStatus"]
                        .ToString();

                    // ASSIGNED DATE
                    singleCase.AssignedDate =
                        Convert.ToDateTime(
                            reader["AssignedDate"]);

                    // CLOSED DATE
                    if (reader["ClosedDate"]
                        != DBNull.Value)
                    {
                        singleCase.ClosedDate =
                            Convert.ToDateTime(
                                reader["ClosedDate"]);
                    }

                    cases.Add(
                        singleCase);
                }
            }

            return cases;
        }
        // =========================================
        // GET CASES BY OFFICER
        // =========================================

        public List<Case>
        GetCasesByOfficer(
            int officerId)
        {
            List<Case> cases =
                new List<Case>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
        @"
SELECT
    c.CaseID,
    c.ComplaintID,
    cp.Title,
    c.CurrentOfficerID,
    c.CaseStatus,
    c.AssignedDate,
    c.ClosedDate,
    c.ClosingRemarks
FROM Cases c

INNER JOIN Complaints cp
    ON c.ComplaintID =
    cp.ComplaintID

WHERE c.CurrentOfficerID =
    @OfficerID

AND c.CaseStatus != 'Closed'
";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@OfficerID",
                    officerId);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    Case c =
                        new Case();

                    c.CaseID =
                        Convert.ToInt32(
                            reader["CaseID"]);

                    c.ComplaintID =
                        Convert.ToInt32(
                            reader["ComplaintID"]);

                    // COMPLAINT TITLE
                    c.ComplaintTitle =
                        reader["Title"]
                        .ToString();

                    c.CurrentOfficerID =
                        Convert.ToInt32(
                            reader["CurrentOfficerID"]);

                    c.CaseStatus =
                        reader["CaseStatus"]
                        .ToString();

                    c.AssignedDate =
                        Convert.ToDateTime(
                            reader["AssignedDate"]);

                    if (reader["ClosedDate"]
                        != DBNull.Value)
                    {
                        c.ClosedDate =
                            Convert.ToDateTime(
                                reader["ClosedDate"]);
                    }

                    // CLOSING REMARKS
                    if (reader["ClosingRemarks"]
                        != DBNull.Value)
                    {
                        c.ClosingRemarks =
                            reader["ClosingRemarks"]
                            .ToString();
                    }

                    cases.Add(c);
                }
            }

            return cases;
        }

        // =========================================
        // CREATE CASE
        // =========================================

        public void CreateCase(
            Case newCase)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
            INSERT INTO Cases
            (
                ComplaintID,
                CurrentOfficerID,
                CaseStatus,
                AssignedDate
            )
            VALUES
            (
                @ComplaintID,
                @CurrentOfficerID,
                @CaseStatus,
                @AssignedDate
            )";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@ComplaintID",
                    newCase.ComplaintID);

                cmd.Parameters.AddWithValue(
                    "@CurrentOfficerID",
                    newCase.CurrentOfficerID);

                cmd.Parameters.AddWithValue(
                    "@CaseStatus",
                    newCase.CaseStatus);

                cmd.Parameters.AddWithValue(
                    "@AssignedDate",
                    newCase.AssignedDate);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // =========================================
        // CLOSE CASE
        // =========================================

        public void CloseCase(
    int caseId,
    string remarks)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        UPDATE Cases
        SET
            CaseStatus = 'Closed',
            ClosedDate = GETDATE(),
            ClosingRemarks = @ClosingRemarks
        WHERE CaseID = @CaseID
        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@CaseID",
                    caseId);

                cmd.Parameters.AddWithValue(
                    "@ClosingRemarks",
                    remarks);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // =========================================
        // UPDATE CASE STATUS
        // =========================================

        public void UpdateCaseStatus(
            int caseId,
            string status,
            string remarks)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query = "";

                if (status == "Closed")
                {
                    query = @"

        UPDATE Cases
        SET CaseStatus=@Status,
       ClosedDate = @ClosedDate,
       ClosingRemarks = @Remarks

        WHERE CaseID=@CaseID
        ";
                }
                else
                {
                    query = @"
UPDATE Cases
SET
    CaseStatus = @Status
WHERE CaseID = @CaseID";
                }

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    status);

                cmd.Parameters.AddWithValue(
                    "@CaseID",
                    caseId);
                if (status == "Closed")
                {
                    cmd.Parameters.AddWithValue(
                        "@ClosedDate",
                        DateTime.Now);

                    cmd.Parameters.AddWithValue(
                "@Remarks",
                remarks);
                }

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }



        // =========================================
        // CHECK IF COMPLAINT ASSIGNED
        // =========================================

        public bool IsComplaintAssigned(
            int complaintID)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
            SELECT COUNT(*)
            FROM Cases
            WHERE ComplaintID =
            @ComplaintID
            ";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters
                    .AddWithValue(
                    "@ComplaintID",
                    complaintID);

                con.Open();

                int count =
                    (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }

        // =========================================
        // CHECK CASE STATUS
        // =========================================

        public string GetCaseStatus(
            int caseId)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        SELECT CaseStatus
        FROM Cases
        WHERE CaseID=@CaseID
        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@CaseID",
                    caseId);

                con.Open();

                object result =
                    cmd.ExecuteScalar();

                if (result != null)
                {
                    return result.ToString();
                }

                return "";
            }
        }

        // GET CLOSED CASES COUNT

        public int GetResolvedCasesCount(
            int officerId)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        SELECT COUNT(*)
        FROM Cases
        WHERE CurrentOfficerID =
        @OfficerID

        AND CaseStatus =
        'Closed'
        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@OfficerID",
                    officerId);

                con.Open();

                return (int)
                    cmd.ExecuteScalar();
            }
        }
    }
}