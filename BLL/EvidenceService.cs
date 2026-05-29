using CrimeReportingSystem.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrimeReportingSystem.Models;

namespace CrimeReportingSystem.BLL
{
    public class EvidenceService
    {
        EvidenceRepository repo =
            new EvidenceRepository();

        public void AddEvidence(
            Evidence evidence)
        {
            repo.AddEvidence(evidence);
        }

        public List<Evidence> GetAll()
        {
            return repo.GetAllEvidence();
        }

        public Evidence GetById(int id)
        {
            List<Evidence> evidences =
                repo.GetAllEvidence();

            foreach (Evidence evidence
                in evidences)
            {
                if (evidence.EvidenceID == id)
                {
                    return evidence;
                }
            }

            return null;
        }

        public void DeleteEvidence(int id)
        {
            repo.DeleteEvidence(id);
        }

        public bool EvidenceExists(
    int caseId,
    string fileNamee)
        {
            return repo.EvidenceExists(
                caseId,
                fileNamee);
        }

        public List<Evidence>
        GetEvidenceByCase(
            int caseId)
        {
            return repo
                .GetEvidenceByCase(
                caseId);
        }
    }
}