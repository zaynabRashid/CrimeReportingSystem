using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class RecentAlertService
    {
        RecentAlertRepository repo =
            new RecentAlertRepository();

        public List<RecentAlert>
        GetRecentAlerts()
        {
            return repo
                .GetRecentAlerts();
        }
    }
}
