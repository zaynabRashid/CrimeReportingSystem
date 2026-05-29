using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrimeReportingSystem.Models;

namespace CrimeReportingSystem.DAL
{
    public class UserRepository
    {
        DatabaseConnection db =
            new DatabaseConnection();

        // ===================================
        // REGISTER USER
        // ===================================

        public int RegisterUser(
    User user)
        {
            int generatedUserID = 0;

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        INSERT INTO Users
        (
            FullName,
            Email,
            Passwordd,
            PhoneNumber,
            Address,
            RoleID
        )
        OUTPUT INSERTED.UserID
        VALUES
        (
            @FullName,
            @Email,
            @Passwordd,
            @PhoneNumber,
            @Address,
            @RoleID
        )";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@FullName",
                    user.FullName);

                cmd.Parameters.AddWithValue(
                    "@Email",
                    user.Email);

                cmd.Parameters.AddWithValue(
                    "@Passwordd",
                    user.Passwordd);

                cmd.Parameters.AddWithValue(
                    "@PhoneNumber",
                    user.PhoneNumber);

                cmd.Parameters.AddWithValue(
                    "@Address",
                    user.Address);

                cmd.Parameters.AddWithValue(
                    "@RoleID",
                    user.RoleID);

                con.Open();
                generatedUserID =
    Convert.ToInt32(
        cmd.ExecuteScalar());

            }
                return generatedUserID;
        }

        // ===================================
        // LOGIN
        // ===================================

        public User Login(
    string email,
    string password)
        {
            User user = null;

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
        SELECT *
        FROM Users
        WHERE Email=@Email
        AND Passwordd=@Passwordd";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@Email",
                    email);

                cmd.Parameters.AddWithValue(
                    "@Passwordd",
                    password);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    user =
                        new User();

                    user.UserID =
                        Convert.ToInt32(
                            reader["UserID"]);

                    user.FullName =
                        reader["FullName"]
                        .ToString();

                    user.Email =
                        reader["Email"]
                        .ToString();

                    user.Passwordd =
                        reader["Passwordd"]
                        .ToString();

                    user.PhoneNumber =
                        reader["PhoneNumber"]
                        .ToString();

                    user.Address =
                        reader["Address"]
                        .ToString();

                    user.RoleID =
                        Convert.ToInt32(
                            reader["RoleID"]);
                }
            }

            return user;
        }

        // ===================================
        // GET USERS BY ROLE
        // ===================================

        public List<User>
        GetUsersByRole(
            int roleID)
        {
            List<User> users =
                new List<User>();

            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"
                SELECT *
                FROM Users
                WHERE RoleID=@RoleID";

                SqlCommand cmd =
                    new SqlCommand(
                    query,
                    con);

                cmd.Parameters.AddWithValue(
                    "@RoleID",
                    roleID);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    User user =
                        new User();

                    user.UserID =
                        Convert.ToInt32(
                            reader["UserID"]);

                    user.FullName =
                        reader["FullName"]
                        .ToString();

                    user.Email =
                        reader["Email"]
                        .ToString();

                    user.PhoneNumber =
                        reader["PhoneNumber"]
                        .ToString();

                    user.Address =
                        reader["Address"]
                        .ToString();

                    user.RoleID =
                        Convert.ToInt32(
                            reader["RoleID"]);

                    users.Add(user);
                }
            }

            return users;
        }

        // ===================================
        // GET USERS BY ID
        // ===================================
        public User GetUserByID(
    int userID)
        {
            using (SqlConnection con =
                db.GetConnection())
            {
                string query =
                @"SELECT * FROM Users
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
                    User user =
                        new User();

                    user.UserID =
                        Convert.ToInt32(
                            reader["UserID"]);

                    user.FullName =
                        reader["FullName"]
                        .ToString();

                    return user;
                }
            }

            return null;
        }

    }
}
