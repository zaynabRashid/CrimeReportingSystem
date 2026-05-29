using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.DAL
{
    public class NotificationRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // ===================================
        // ADD NOTIFICATION
        // ===================================

        public void AddNotification(
            Notification notification)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
                INSERT INTO Notifications
                (
                    UserID,
                    Messagee,
                    IsRead,
                    SentAt
                )
                VALUES
                (
                    @UserID,
                    @Messagee,
                    0,
                    GETDATE()
                )";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@UserID",
                    notification.UserID);

                cmd.Parameters.AddWithValue(
                    "@Messagee",
                    notification.Messagee);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // ===================================
        // GET USER NOTIFICATIONS
        // ===================================

        public List<Notification>
        GetUserNotifications(
            int userID)
        {
            List<Notification> notifications =
                new List<Notification>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
                SELECT *
                FROM Notifications
                WHERE UserID=@UserID
                ORDER BY SentAt DESC";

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

                while (reader.Read())
                {
                    Notification notification =
                        new Notification();

                    notification.NotificationID =
                        Convert.ToInt32(
                            reader["NotificationID"]);

                    notification.UserID =
                        Convert.ToInt32(
                            reader["UserID"]);

                    notification.Messagee =
                        reader["Messagee"]
                        .ToString();

                    notification.IsRead =
                        Convert.ToBoolean(
                            reader["IsRead"]);

                    notification.SentAt =
                        Convert.ToDateTime(
                            reader["SentAt"]);

                    notifications.Add(
                        notification);
                }
            }

            return notifications;
        }
    }
}

