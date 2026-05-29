using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class User : BaseEntity
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Passwordd { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int RoleID { get; set; }

        public bool VerifyPassword(string password)
        {
            return Passwordd == password;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"User ID: {UserID}\n" +
                $"Name: {FullName}\n" +
                $"Email: {Email}\n" +
                $"Phone: {PhoneNumber}\n" +
                $"Address: {Address}"
            );
        }
    }
}
