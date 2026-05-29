using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class UserService
    {
        UserRepository repo =
            new UserRepository();

        // ===================================
        // REGISTER USER
        // ===================================

        public int RegisterUser(
    User user)
        {
            return repo.RegisterUser(
                user);
        }

        // ===================================
        // LOGIN
        // ===================================

        public User Login(
            string email,
            string password)
        {
            return repo.Login(
                email,
                password);
        }

        // ===================================
        // GET USERS BY ROLE
        // ===================================

        public List<User>
        GetUsersByRole(
            int roleID)
        {
            return repo.GetUsersByRole(
                roleID);
        }


        // ===================================
        // GET USERS BY ID
        // ===================================
        public User GetUserByID(
    int userID)
        {
            return repo.GetUserByID(
                userID);
        }
    }
}
