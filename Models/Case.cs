using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Case : BaseEntity
    {
        public int CaseID { get; set; }

        public int ComplaintID { get; set; }

        public int CurrentOfficerID { get; set; }

        public string OfficerName { get; set; }

        public string CaseStatus { get; set; }

        public string ComplaintTitle{ get; set; }

        public string ClosingRemarks { get; set; }
        public DateTime AssignedDate { get; set; }

        public DateTime? ClosedDate { get; set; }

        public DateTime Deadline { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"{CaseID} | " +
                $"{CaseStatus} | " +
                $"{Deadline.ToShortDateString()}");
        }
    }
}
