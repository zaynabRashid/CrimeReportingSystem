using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Role : BaseEntity
    {
        public int RoleID { get; set; }

        public string RoleName { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"Role ID: {RoleID}\n" +
                $"Role Name: {RoleName}"
            );
        }
    }
}
