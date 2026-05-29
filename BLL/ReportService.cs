using CrimeReportingSystem.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class ReportService
    {
        ReportRepository repo =
            new ReportRepository();

        public int TotalComplaints()
        {
            return repo.GetCount(
                "Complaints");
        }

        public int ApprovedComplaints()
        {
            return       repo.GetComplaintStatusCount(
                "Approved");
        }

        public int RejectedComplaints()
        {
            return repo.GetComplaintStatusCount(
                "Rejected");
        }

        public int PendingComplaints()
        {
            return repo.GetComplaintStatusCount(
                "Pending");
        }

        public int TotalOfficers()
        {
            return repo.GetRoleCount(2);
        }

        public int TotalCitizens()
        {
            return repo.GetRoleCount(3);
        }

        public int TotalCases()
        {
            return repo.GetCount(
                "Cases");
        }

        public int ClosedCases()
        {
            return repo.GetCaseStatusCount(
                "Closed");
        }

        public int InProgressCases()
        {
            return repo.GetCaseStatusCount(
                "In Progress");
        }
    }
}
