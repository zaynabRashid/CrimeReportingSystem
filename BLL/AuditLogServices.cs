using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrimeReportingSystem.DAL;

namespace CrimeReportingSystem.BLL
{
    public class AuditLogService
    {
        AuditLogRepository repo =
            new AuditLogRepository();

        // ADD LOG
        public void AddLog(
            AuditLog log)
        {
            repo.AddLog(log);
        }

        // GET ALL LOGS
        public List<AuditLog>
        GetAllLogs()
        {
            return repo.GetAllLogs();
        }
    }
}
