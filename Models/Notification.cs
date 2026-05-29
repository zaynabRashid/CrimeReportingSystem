using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.Models
{
    public class Notification : BaseEntity
    {
        public int NotificationID { get; set; }

        public int UserID { get; set; }

        public string Messagee { get; set; }

        public bool IsRead { get; set; }

        public DateTime SentAt { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"{NotificationID} | " +
                $"{Messagee}");
        }
    }
}
