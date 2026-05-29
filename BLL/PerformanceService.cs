using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class PerformanceService
    {
        PerformanceRepository repo =
            new PerformanceRepository();

        public OfficerPerformance
        GetPerformanceByOfficer(
            int officerId)
        {
            return repo
                .GetPerformanceByOfficer(
                    officerId);
        }
    }
}
