using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class OfficerService :
        IService<Officer>
    {
        OfficerRepository repo =
            new OfficerRepository();

        // GET ALL OFFICERS
        public List<Officer> GetAll()
        {
            return repo.GetAll();
        }


        // GET BY ID
        public Officer GetById(int id)
        {
            List<Officer> officers =
                repo.GetAll();

            foreach (Officer officer
                in officers)
            {
                if (officer.OfficerID == id)
                {
                    return officer;
                }
            }

            return null;
        }

        // AVAILABLE OFFICERS
        public List<Officer>
        GetAvailableOfficers()
        {
            return repo
                .GetAvailableOfficers();
        }

        // OFFICER BY USER ID
        public Officer GetOfficerByUserID(
    int userID)
        {
            return repo.GetOfficerByUserID(
                userID);
        }

        // ADD OFFICER
        public void AddOfficer(
    Officer officer)
        {
            repo.AddOfficer(
                officer);
        }
    }
}
