using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Zone : BaseEntity
    {
        public int ZoneID { get; set; }

        public string ZoneName { get; set; }

        public string RiskLevel { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Zone ID: {ZoneID}\n" +
                $"Zone Name: {ZoneName}\n" +
                $"Risk Level: {RiskLevel}"
            );
        }
    }
}
