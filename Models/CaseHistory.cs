using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class CaseStatusHistory : BaseEntity
    {
        public int HistoryID { get; set; }

        public int CaseID { get; set; }

        public string OldStatus { get; set; }

        public string NewStatus { get; set; }

        public int ChangedBy { get; set; }

        public DateTime ChangedAt { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"History ID: {HistoryID}\n" +
                $"Case ID: {CaseID}\n" +
                $"Old Status: {OldStatus}\n" +
                $"New Status: {NewStatus}"
            );
        }
    }
}
