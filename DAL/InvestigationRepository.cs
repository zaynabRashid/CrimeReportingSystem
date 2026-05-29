using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class InvestigationRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // ADD UPDATE
        public void AddUpdate(
            InvestigationUpdate update)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"INSERT INTO
                  InvestigationUpdates
                  (
                    CaseID,
                    OfficerID,
                    UpdateTextt,
                    UpdateDate
                  )
                  VALUES
                  (
                    @CaseID,
                    @OfficerID,
                    @UpdateTextt,
                    GETDATE()
                  )";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters
                    .AddWithValue(
                    "@CaseID",
                    update.CaseID);

                cmd.Parameters
                    .AddWithValue(
                    "@OfficerID",
                    update.OfficerID);

                cmd.Parameters
                    .AddWithValue(
                    "@UpdateTextt",
                    update.UpdateTextt);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // GET UPDATES BY CASE
        public List<InvestigationUpdate>
        GetUpdatesByCase(
            int caseId)
        {
            List<InvestigationUpdate>
                updates =
                new List
                <InvestigationUpdate>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT *
                  FROM InvestigationUpdates
                  WHERE CaseID=@CaseID";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters
                    .AddWithValue(
                    "@CaseID",
                    caseId);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    InvestigationUpdate
                        update =
                        new InvestigationUpdate();

                    update.UpdateID =
                        (int)reader["UpdateID"];

                    update.UpdateTextt =
                        reader["UpdateTextt"]
                        .ToString();

                    update.UpdateDate =
                        (DateTime)
                        reader["UpdateDate"];

                    updates.Add(update);
                }
            }

            return updates;
        }
    }
}
