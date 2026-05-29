using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class AssignmentService :
        IService<Assignment>
    {
        AssignmentRepository repo =
            new AssignmentRepository();

        public void AddAssignment( Assignment assignment)
        {
            repo.AddAssignment(assignment);
        }

        public List<Assignment> GetAll()
        {
            return repo.GetAllAssignments();
        }

        public Assignment GetById(int id)
        {
            List<Assignment>
                assignments =
                repo.GetAllAssignments();

            foreach (Assignment a
                in assignments)
            {
                if (a.AssignmentID == id)
                {
                    return a;
                }
            }

            return null;
        }
    }
}
