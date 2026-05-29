using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class AnonymousTokenRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // ===================================
        // ADD TOKEN
        // ===================================

        public int AddToken(
            AnonymousToken token)
        {
            int generatedTokenID = 0;

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
                INSERT INTO AnonymousTokens
                (
                    ComplaintID,
                    TrackingToken
                )
                OUTPUT INSERTED.TokenID
                VALUES
                (
                    @ComplaintID,
                    @TrackingToken
                )";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters.AddWithValue(
                    "@ComplaintID",
                    token.ComplaintID);

                cmd.Parameters.AddWithValue(
                    "@TrackingToken",
                    token.TrackingToken);

                con.Open();

                generatedTokenID =
                    (int)cmd.ExecuteScalar();
            }

            return generatedTokenID;
        }

        // ===================================
        // GET TOKEN BY TRACKING TOKEN
        // ===================================

        public AnonymousToken GetByToken(
            string trackingToken)
        {
            AnonymousToken token = null;

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
                SELECT *
                FROM AnonymousTokens
                WHERE TrackingToken=@TrackingToken";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters.AddWithValue(
                    "@TrackingToken",
                    trackingToken);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    token =
                        new AnonymousToken();

                    token.TokenID =
                        (int)reader["TokenID"];

                    token.ComplaintID =
                        (int)reader["ComplaintID"];

                    token.TrackingToken =
                        reader["TrackingToken"]
                        .ToString();
                }
            }

            return token;
        }
    }
}
