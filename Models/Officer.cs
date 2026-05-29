using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Officer : User
    {
        public int OfficerID { get; set; }

        public string BadgeNumber { get; set; }

        public int DepartmentID { get; set; }

        public string RankName { get; set; }

        public string AvailabilityStatus { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"{OfficerID} | " +
                $"{FullName} | " +
                $"{RankName} | " +
                $"{AvailabilityStatus}");
        }
    }
}
