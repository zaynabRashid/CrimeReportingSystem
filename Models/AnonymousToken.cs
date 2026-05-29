using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class AnonymousToken
    {
        public int TokenID { get; set; }

        public int ComplaintID { get; set; }

        public string TrackingToken { get; set; }
    }
}
