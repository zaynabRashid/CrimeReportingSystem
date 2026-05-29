using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class CaseService :
        IService<Case>
    {
        CaseRepository repo =
            new CaseRepository();

        // ===================================
        // GET ALL CASES
        // ===================================

        public List<Case> GetAll()
        {
            return repo.GetAllCases();
        }

        // ===================================
        // GET CASE BY ID
        // ===================================

        public Case GetById(
            int id)
        {
            List<Case> cases =
                repo.GetAllCases();

            foreach (Case c
                in cases)
            {
                if (c.CaseID == id)
                {
                    return c;
                }
            }

            return null;
        }

        // ===================================
        // CREATE CASE
        // ===================================

        public void CreateCase(
            Case newCase)
        {
            repo.CreateCase(
                newCase);
        }

        // ===================================
        // CLOSE CASE
        // ===================================
        public void CloseCase(
            int caseId,
            string remarks)
        {
            repo.CloseCase(
                caseId,
                remarks);
        }

        // ===================================
        //  UPDATE CASE
        // ===================================

        public void UpdateCaseStatus(
    int caseID,
    string status,
    string remarks)
        {
            repo.UpdateCaseStatus(
                caseID,
                status,
                remarks);
        }


        // ===================================
        // GET OFFICER CASES
        // ===================================

        public List<Case>
        GetOfficerCases(
            int officerId)
        {
            return repo
                .GetCasesByOfficer(
                officerId);
        }

        // ===================================
        // CHECK ASSIGNED
        // ===================================

        public bool IsComplaintAssigned(
            int complaintID)
        {
            return repo
                .IsComplaintAssigned(
                complaintID);
        }

        // ===================================
        // GET ALL CASES
        // ===================================

        public List<Case> GetAllCases()
        {
            return repo
                .GetAllCases();
        }

        // ===================================
        // GET CASE STATUS
        // ===================================  
        public string GetCaseStatus(
    int caseId)
        {
            return repo.GetCaseStatus(
                caseId);
        }


        // ===================================
        // GET RESOLVED CASES STATUS
        // =================================== 
        public int GetResolvedCasesCount(
    int officerId)
        {
            return repo
                .GetResolvedCasesCount(
                    officerId);
        }


        // ===================================
        // GET CASE BY OFFICER
        // =================================== 
        public List<Case> GetCasesByOfficer(int officerUserID)
        {
            return repo.GetCasesByOfficer(
                officerUserID);
        }
    }
}