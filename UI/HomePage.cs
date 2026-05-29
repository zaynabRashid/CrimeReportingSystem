using CrimeReportingSystem.BLL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.UI
{
    public class HomePage
    {
        // ===================================
        // HOME PAGE
        // ===================================

        public void Start()
        {
            while (true)
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "CRIME REPORTING SYSTEM");

                Console.WriteLine(
                    "1. Admin");

                Console.WriteLine(
                    "2. Officer");

                Console.WriteLine(
                    "3. Citizen");

                Console.WriteLine(
                    "4. Anonymous Complaint");

                Console.WriteLine(
                    "5. Exit");

                int choice =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Choice: ");

                switch (choice)
                {
                    // ADMIN
                    case 1:

                        AdminModule adminModule =
                            new AdminModule();

                        adminModule.ShowAdminPortal();

                        break;

                    // OFFICER
                    case 2:

                        OfficerModule officerModule =
                            new OfficerModule();

                        officerModule.ShowOfficerPortal();

                        break;

                    // CITIZEN
                    case 3:

                        CitizenModule citizenModule =
                            new CitizenModule();

                        citizenModule.ShowCitizenPortal();

                        break;

                    // ANONYMOUS
                    case 4:

                        AnonymousComplaintModule anonymous =
                            new AnonymousComplaintModule();

                        anonymous.ShowAnonymousMenu();

                        break;

                    // EXIT
                    case 5:

                        Environment.Exit(0);

                        break;

                    default:

                        ConsoleHelper.PrintError(
                            "Invalid Choice");

                        ConsoleHelper.Pause();

                        break;
                }
            }
        }
    }
}