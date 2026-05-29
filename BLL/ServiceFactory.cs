using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public static class ServiceFactory
    {
        public static UserService
        GetUserService()
        {
            return new UserService();
        }

        public static CaseService
        GetCaseService()
        {
            return new CaseService();
        }

        public static OfficerService
        GetOfficerService()
        {
            return new OfficerService();
        }

        public static InvestigationService
        GetInvestigationService()
        {
            return new InvestigationService();
        }

        public static NotificationService
        GetNotificationService()
        {
            return new NotificationService();
        }

        public static ReportService
        GetReportService()
        {
            return new ReportService();
        }

        public static PerformanceService
        GetPerformanceService()
        {
            return new PerformanceService();
        }
        public static EvidenceService
        GetEvidenceService()
        {
            return new EvidenceService();
        }
        public static AuditLogService
        GetAuditLogService()
        {
            return new AuditLogService();
        }

        public static ComplaintService
GetComplaintService()
        {
            return new ComplaintService();
        }

        public static AnonymousTokenService
        GetAnonymousTokenService()
        {
            return new AnonymousTokenService();
        }
    }
}
