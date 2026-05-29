using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class ComplaintService
    {
        ComplaintRepository complaintRepo =
            new ComplaintRepository();

        // ===================================
        // FILE COMPLAINT
        // ===================================

        public int FileComplaint(
            Complaint complaint)
        {
            return complaintRepo
                .FileComplaint(
                complaint);
        }

        // ===================================
        // GET ALL COMPLAINTS
        // ===================================

        public List<Complaint> GetAll()
        {
            return complaintRepo
                .GetAll();
        }

        // ===================================
        // GET COMPLAINT BY ID
        // ===================================

        public Complaint GetById(
            int complaintID)
        {
            return complaintRepo
                .GetById(
                complaintID);
        }

        // ===================================
        // GET COMPLAINTS BY CITIZEN
        // ===================================

        public List<Complaint>
        GetComplaintsByCitizen(
            int citizenID)
        {
            return complaintRepo
                .GetComplaintsByCitizen(
                citizenID);
        }

        // ===================================
        // UPDATE COMPLAINT STATUS
        // ===================================

        public bool UpdateStatus(
            int complaintID,
            string status)
        {
            return complaintRepo
                .UpdateStatus(
                complaintID,
                status);
        }

        public List<Complaint>
GetAllComplaintsByCitizen(
    int citizenID)
        {
            return complaintRepo
                .GetAllComplaintsByCitizen(
                    citizenID);
        }
    }
}