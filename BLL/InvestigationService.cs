using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class InvestigationService
    {
        InvestigationRepository repo =
            new InvestigationRepository();

        // ADD UPDATE
        public void AddUpdate(
            InvestigationUpdate update)
        {
            repo.AddUpdate(update);
        }

        // GET UPDATES
        public List<InvestigationUpdate>
        GetUpdatesByCase(
            int caseId)
        {
            return repo
                .GetUpdatesByCase(
                caseId);
        }
    }
}
