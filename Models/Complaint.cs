using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Complaint : BaseEntity
    {
        public int ComplaintID { get; set; }

        public int? CitizenID { get; set; }

        public int TypeID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string IncidentLocation { get; set; }

        public DateTime IncidentDate { get; set; }

        public bool IsEmergency { get; set; }

        public string PriorityLevel { get; set; }

        public string Status { get; set; }

        public bool IsAnonymous { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"{ComplaintID} | " +
                $"{Title} | " +
                $"{PriorityLevel} | " +
                $"{Status}");
        }
    }
}
