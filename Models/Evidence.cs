using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Evidence
    {
        public int EvidenceID { get; set; }

        public int CaseID { get; set; }

        public string FileNamee { get; set; }

        public string FilePath { get; set; }

        public string FileHash { get; set; }

        public int UploadedBy { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}
