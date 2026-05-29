using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class OfficerPerformance : BaseEntity
    {
        public int PerformanceID { get; set; }

        public int OfficerID { get; set; }

        public double AverageResponseTime { get; set; }

        public double Rating { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Performance ID: {PerformanceID}\n" +
                $"Officer ID: {OfficerID}\n" +
                $"Rating: {Rating}"
            );
        }
    }
}
