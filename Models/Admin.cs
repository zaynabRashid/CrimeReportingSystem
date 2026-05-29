using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Admin : User
    {
        public int AdminID { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Admin ID: {AdminID}\n" +
                $"Name: {FullName}\n" +
                $"Email: {Email}"
            );
        }
    }
}
