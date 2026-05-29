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
    public class ComplaintRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // ===================================
        // FILE COMPLAINT
        // ===================================

        public int FileComplaint(
            Complaint complaint)
        {
            int generatedComplaintID = 0;

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
@"
INSERT INTO Complaints
(
    CitizenID,
    TypeID,
    Title,
    Description,
    IncidentLocation,
    IncidentDate,
    IsEmergency,
    PriorityLevel,
    Status,
    IsAnonymous,
    CreatedAt
)

VALUES
(
    @CitizenID,
    @TypeID,
    @Title,
    @Description,
    @IncidentLocation,
    @IncidentDate,
    @IsEmergency,
    @PriorityLevel,
    @Status,
    @IsAnonymous,
    GETDATE()
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                if (complaint.CitizenID == null)
                {
                    cmd.Parameters.AddWithValue(
                        "@CitizenID",
                        DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue(
                        "@CitizenID",
                        complaint.CitizenID);
                }

                cmd.Parameters.AddWithValue(
                    "@TypeID",
                    complaint.TypeID);

                cmd.Parameters.AddWithValue(
                    "@Title",
                    complaint.Title);

                cmd.Parameters.AddWithValue(
                    "@Description",
                    complaint.Description);

                cmd.Parameters.AddWithValue(
                    "@IncidentLocation",
                    complaint.IncidentLocation);

                cmd.Parameters.AddWithValue(
                    "@IncidentDate",
                    complaint.IncidentDate);

                cmd.Parameters.AddWithValue(
                    "@IsEmergency",
                    complaint.IsEmergency);

                cmd.Parameters.AddWithValue(
                    "@PriorityLevel",
                    complaint.PriorityLevel);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    complaint.Status);

                cmd.Parameters.AddWithValue(
                    "@IsAnonymous",
                    complaint.IsAnonymous);

                con.Open();


                Console.WriteLine(
    "Citizen ID Saving: " +
    complaint.CitizenID);

                generatedComplaintID =
    Convert.ToInt32(
        cmd.ExecuteScalar());
            }

            return generatedComplaintID;
        }

        // ===================================
        // GET ALL COMPLAINTS
        // ===================================

        public List<Complaint> GetAll()
        {
            List<Complaint> complaints =
                new List<Complaint>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                    "SELECT * FROM Complaints";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    Complaint complaint =
                        new Complaint();

                    complaint.ComplaintID =
                        (int)reader["ComplaintID"];

                    if (reader["CitizenID"] != DBNull.Value)
                    {
                        complaint.CitizenID =
                            Convert.ToInt32(
                                reader["CitizenID"]);
                    }

                    complaint.TypeID =
                        Convert.ToInt32(
                        reader["TypeID"]);

                    complaint.Title =
                        reader["Title"]
                        .ToString();

                    complaint.Description =
                        reader["Description"]
                        .ToString();

                    complaint.IncidentLocation =
                        reader["IncidentLocation"]
                        .ToString();

                    complaint.PriorityLevel =
                        reader["PriorityLevel"]
                        .ToString();

                    complaint.Status =
                        reader["Status"]
                        .ToString();

                    complaint.IsAnonymous =
                        Convert.ToBoolean(
                        reader["IsAnonymous"]);

                    complaints.Add(
                        complaint);
                }
            }

            return complaints;
        }

        // ===================================
        // GET COMPLAINT BY ID
        // ===================================

        public Complaint GetById(
            int complaintID)
        {
            Complaint complaint = null;

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
                SELECT *
                FROM Complaints
                WHERE ComplaintID=@ComplaintID";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters.AddWithValue(
                    "@ComplaintID",
                    complaintID);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    complaint =
                        new Complaint();

                    complaint.ComplaintID =
                        (int)reader["ComplaintID"];

                    if (reader["CitizenID"] != DBNull.Value)
                    {
                        complaint.CitizenID =
                            Convert.ToInt32(
                                reader["CitizenID"]);
                    }

                    complaint.TypeID =
                        Convert.ToInt32(
                        reader["TypeID"]);

                    complaint.Title =
                        reader["Title"]
                        .ToString();

                    complaint.Description =
                        reader["Description"]
                        .ToString();

                    complaint.IncidentLocation =
                        reader["IncidentLocation"]
                        .ToString();

                    complaint.PriorityLevel =
                        reader["PriorityLevel"]
                        .ToString();

                    complaint.Status =
                        reader["Status"]
                        .ToString();

                    complaint.IsAnonymous =
                        Convert.ToBoolean(
                        reader["IsAnonymous"]);
                }
            }

            return complaint;
        }

        // ===================================
        // GET COMPLAINTS BY CITIZEN
        // ===================================

        public List<Complaint>
        GetComplaintsByCitizen(
            int citizenID)
        {
            List<Complaint> complaints =
                new List<Complaint>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
                SELECT *
                FROM Complaints
                WHERE CitizenID=@CitizenID";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters.AddWithValue(
                    "@CitizenID",
                    citizenID);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    Complaint complaint =
                        new Complaint();

                    complaint.ComplaintID =
                        (int)reader["ComplaintID"];

                    complaint.Title =
                        reader["Title"]
                        .ToString();

                    complaint.Status =
                        reader["Status"]
                        .ToString();

                    complaint.PriorityLevel =
                        reader["PriorityLevel"]
                        .ToString();

                    complaint.IncidentLocation =
                       reader["IncidentLocation"]
                        .ToString();

                    complaint.IsAnonymous =
                        Convert.ToBoolean(
                        reader["IsAnonymous"]);

                    complaints.Add(
                        complaint);
                }
            }

            return complaints;
        }

        // ===================================
        // UPDATE COMPLAINT STATUS
        // ===================================
        public bool UpdateStatus(
    int complaintID,
    string status)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"UPDATE Complaints
          SET Status=@Status
          WHERE ComplaintID=@ComplaintID";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    status);

                cmd.Parameters.AddWithValue(
                    "@ComplaintID",
                    complaintID);

                con.Open();

                int rows =
                    cmd.ExecuteNonQuery();

                return rows > 0;
            }
        }


        public List<Complaint>
GetAllComplaintsByCitizen(
    int citizenID)
        {
            List<Complaint> complaints =
                new List<Complaint>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        SELECT *
        FROM Complaints
        WHERE CitizenID=@CitizenID";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@CitizenID",
                    citizenID);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    Complaint complaint =
                        new Complaint();

                    complaint.ComplaintID =
                        Convert.ToInt32(
                            reader["ComplaintID"]);

                    complaint.Title =
                        reader["Title"]
                        .ToString();

                    complaint.Status =
                        reader["Status"]
                        .ToString();

                    complaint.PriorityLevel =
                        reader["PriorityLevel"]
                        .ToString();

                    complaints.Add(
                        complaint);
                }
            }

            return complaints;
        }

    }
}
