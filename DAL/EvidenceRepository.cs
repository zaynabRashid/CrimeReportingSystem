using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrimeReportingSystem.Models;

namespace CrimeReportingSystem.DAL
{
    public class EvidenceRepository
    {
        DatabaseConnection db = new DatabaseConnection();

        // ADD EVIDENCE
        public void AddEvidence(Evidence evidence)
        {
            using (SqlConnection con = db.GetConnection())
            {
                try
                {
                    string query =
                    @"INSERT INTO Evidence
                    (
                        CaseID,
                        FileNamee,
                        FilePath,
                        FileHash,
                        UploadedBy
                    )
                    VALUES
                    (
                        @CaseID,
                        @FileNamee,
                        @FilePath,
                        @FileHash,
                        @UploadedBy
                    )";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@CaseID", evidence.CaseID);

                    cmd.Parameters.AddWithValue(
                        "@FileNamee", evidence.FileNamee);

                    cmd.Parameters.AddWithValue(
                        "@FilePath", evidence.FilePath);

                    cmd.Parameters.AddWithValue(
                        "@FileHash", evidence.FileHash);

                    cmd.Parameters.AddWithValue(
                        "@UploadedBy", evidence.UploadedBy);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    Console.WriteLine(
                        "Evidence Added Successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        // GET ALL EVIDENCE
        public List<Evidence> GetAllEvidence()
        {
            List<Evidence> evidences =
                new List<Evidence>();

            using (SqlConnection con = db.GetConnection())
            {
                try
                {
                    string query =
                        "SELECT * FROM Evidence";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Evidence evidence =
                            new Evidence()
                            {
                                EvidenceID =
                                Convert.ToInt32(
                                    reader["EvidenceID"]),

                                CaseID =
                                Convert.ToInt32(
                                    reader["CaseID"]),

                                FileNamee =
                                reader["FileNamee"]
                                .ToString(),

                                FilePath =
                                reader["FilePath"]
                                .ToString(),

                                FileHash =
                                reader["FileHash"]
                                .ToString(),

                                UploadedBy =
                                Convert.ToInt32(
                                    reader["UploadedBy"]),

                                UploadedAt =
                                Convert.ToDateTime(
                                    reader["UploadedAt"])
                            };

                        evidences.Add(evidence);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return evidences;
        }

        // DELETE EVIDENCE
        public void DeleteEvidence(int evidenceId)
        {
            using (SqlConnection con = db.GetConnection())
            {
                try
                {
                    string query =
                    @"DELETE FROM Evidence
                      WHERE EvidenceID=@EvidenceID";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@EvidenceID", evidenceId);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    Console.WriteLine(
                        "Evidence Deleted Successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

        }

        public bool EvidenceExists(
    int caseId,
    string fileName)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        SELECT COUNT(*)
        FROM Evidence
        WHERE CaseID = @CaseID
        AND FileNamee = @FileNamee
        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@CaseID",
                    caseId);

                cmd.Parameters.AddWithValue(
                    "@FileNamee",
                    fileName);

                con.Open();

                int count =
                    (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }


        // GET EVIDENCE BY CASE ID
        public List<Evidence>
GetEvidenceByCase(
    int caseId)
        {
            List<Evidence> evidenceList =
                new List<Evidence>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        SELECT *
        FROM Evidence
        WHERE CaseID = @CaseID
        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@CaseID",
                    caseId);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    Evidence e =
                        new Evidence();

                    e.EvidenceID =
                        Convert.ToInt32(
                            reader["EvidenceID"]);

                    e.FileNamee =
                        reader["FileNamee"]
                        .ToString();

                    evidenceList.Add(e);
                }
            }

            return evidenceList;
        }
    }
}
