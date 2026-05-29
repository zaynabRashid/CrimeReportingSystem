using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class ComplaintType : BaseEntity
    {
        public int TypeID { get; set; }

        public string TypeName { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Type ID: {TypeID}\n" +
                $"Type Name: {TypeName}"
            );
        }
    }
}
