using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Citizen : User
    {
        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Citizen Name: {FullName}\n" +
                $"Email: {Email}"
            );
        }
    }
}
