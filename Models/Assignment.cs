using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Assignment : BaseEntity
    {
        public int AssignmentID { get; set; }

        public int CaseID { get; set; }

        public int OfficerID { get; set; }

        public int AssignedByAdminID { get; set; }

        public DateTime AssignedDate { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Assignment ID: {AssignmentID}\n" +
                $"Case ID: {CaseID}\n" +
                $"Officer ID: {OfficerID}\n" +
                $"Assigned Date: {AssignedDate}"
            );
        }
    }
}
