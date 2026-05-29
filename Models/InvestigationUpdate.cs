using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class InvestigationUpdate
    {
        public int UpdateID { get; set; }

        public int CaseID { get; set; }

        public int OfficerID { get; set; }

        public string UpdateTextt { get; set; }

        public DateTime UpdateDate { get; set; }
    }
}
