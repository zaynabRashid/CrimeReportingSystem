using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class AuditLog : BaseEntity
    {
        public int LogID { get; set; }

        public int? UserID { get; set; }

        public string ActionType { get; set; }

        public string ActionDescription { get; set; }

        public DateTime ActionDate { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Log ID: {LogID}\n" +
                $"User ID: {UserID}\n" +
                $"Action: {ActionType}\n" +
                $"Description: {ActionDescription}"
            );
        }
    }
}
