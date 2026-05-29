using CrimeReportingSystem.BLL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.UI
{
    public class AnonymousComplaintModule
    {
        ComplaintService complaintService =
            ServiceFactory.GetComplaintService();

        AnonymousTokenService tokenService =
            ServiceFactory.GetAnonymousTokenService();

        // ===================================
        // ANONYMOUS MENU
        // ===================================

        public void ShowAnonymousMenu()
        {
            while (true)
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "ANONYMOUS COMPLAINT");

                Console.WriteLine(
                    "1. File Complaint");

                Console.WriteLine(
                    "2. Track Complaint");

                Console.WriteLine(
                    "3. Back");

                int choice =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Choice: ");

                switch (choice)
                {
                    case 1:

                        FileAnonymousComplaint();

                        ConsoleHelper.Pause();

                        break;

                    case 2:

                        TrackAnonymousComplaint();

                        ConsoleHelper.Pause();

                        break;

                    case 3:

                        return;

                    default:

                        ConsoleHelper.PrintError(
                            "Invalid Choice");

                        ConsoleHelper.Pause();

                        break;
                }
            }
        }

        // ===================================
        // FILE ANONYMOUS COMPLAINT
        // ===================================

        public void FileAnonymousComplaint()
        {
            try
            {
                Complaint complaint =
                    new Complaint();


                complaint.CitizenID = null;

                Console.WriteLine(
    "\nSELECT COMPLAINT TYPE");

                Console.WriteLine("1. Robbery");
                Console.WriteLine("2. Cyber Crime");
                Console.WriteLine("3. Fraud");
                Console.WriteLine("4. Kidnapping");
                Console.WriteLine("5. Harassment");
                Console.WriteLine("6. Vehicle Theft");
                Console.WriteLine("7. Murder");
                Console.WriteLine("8. Domestic Violence");
                Console.WriteLine("9. Bribery");
                Console.WriteLine("10. Drug Trafficking");
                Console.WriteLine("11. Extortion");
                Console.WriteLine("12. Mobile Snatching");
                Console.WriteLine("13. Online Scam");
                Console.WriteLine("14. Property Dispute");
                Console.WriteLine("15. Assault");
                Console.WriteLine("16. Other");

                int typeChoice =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Choice: ");

                switch (typeChoice)
                {
                    case 1:

                        complaint.TypeID = 1;
                        complaint.Title = "Robbery";

                        break;

                    case 2:

                        complaint.TypeID = 2;
                        complaint.Title = "Cyber Crime";

                        break;

                    case 3:

                        complaint.TypeID = 3;
                        complaint.Title = "Fraud";

                        break;

                    case 4:

                        complaint.TypeID = 4;
                        complaint.Title = "Kidnapping";

                        break;

                    case 5:

                        complaint.TypeID = 5;
                        complaint.Title = "Harassment";

                        break;

                    case 6:

                        complaint.TypeID = 6;
                        complaint.Title = "Vehicle Theft";

                        break;

                    case 7:

                        complaint.TypeID = 7;
                        complaint.Title = "Murder";

                        break;

                    case 8:

                        complaint.TypeID = 8;
                        complaint.Title = "Domestic Violence";

                        break;

                    case 9:

                        complaint.TypeID = 9;
                        complaint.Title = "Bribery";

                        break;

                    case 10:

                        complaint.TypeID = 10;
                        complaint.Title = "Drug Trafficking";

                        break;

                    case 11:

                        complaint.TypeID = 11;
                        complaint.Title = "Extortion";

                        break;

                    case 12:

                        complaint.TypeID = 12;
                        complaint.Title = "Mobile Snatching";

                        break;

                    case 13:

                        complaint.TypeID = 13;
                        complaint.Title = "Online Scam";

                        break;

                    case 14:

                        complaint.TypeID = 14;
                        complaint.Title = "Property Dispute";

                        break;

                    case 15:

                        complaint.TypeID = 15;
                        complaint.Title = "Assault";

                        break;

                    case 16:

                        complaint.TypeID = 16;
                        complaint.Title = "Other";

                        break;

                    default:

                        ConsoleHelper.PrintError(
                            "Invalid Complaint Type");

                        return;
                }

                complaint.Title =
                    ConsoleHelper.GetStringInput(
                    "Title: ");

                complaint.Description =
                    ConsoleHelper.GetStringInput(
                    "Description: ");

                complaint.IncidentLocation =
                    ConsoleHelper.GetStringInput(
                    "Location: ");

                complaint.IncidentDate =
                    DateTime.Now;

                complaint.IsEmergency =
                    false;

                complaint.PriorityLevel =
                    "Medium";

                complaint.Status =
                    "Pending";

                complaint.IsAnonymous =
                    true;

                complaint.CreatedAt =
                    DateTime.Now;


                int generatedComplaintID =
                    complaintService.FileComplaint(
                        complaint);

                // ==========================
                // GENERATE TRACKING TOKEN
                // ==========================

                Random random =
                    new Random();

                string trackingToken =
                    "ANON" +
                    random.Next(
                        1000,
                        9999);

                // ==========================
                // CREATE TOKEN OBJECT
                // ==========================

                AnonymousToken token =
                    new AnonymousToken();

                token.ComplaintID =
                    generatedComplaintID;

                token.TrackingToken =
                    trackingToken;

                // ==========================
                // SAVE TOKEN
                // ==========================

                int generatedTokenID =
                    tokenService.AddToken(
                        token);

                // ==========================
                // SUCCESS MESSAGE
                // ==========================

                ConsoleHelper.PrintSuccess(
                    "Anonymous Complaint Filed Successfully");

                Console.WriteLine();

                Console.ForegroundColor =
                    ConsoleColor.Yellow;

                Console.WriteLine(
                    "Generated Complaint ID: " +
                    generatedComplaintID);

                Console.WriteLine();

                Console.WriteLine(
                    "Generated Token ID: " +
                    generatedTokenID);

                Console.WriteLine();

                Console.WriteLine(
                    "Tracking Token: " +
                    trackingToken);

                Console.ResetColor();

                Console.WriteLine();

                Console.WriteLine(
                    "Save this tracking token carefully.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(
                    "System Error: " +
                    ex.Message);
            }
        }

        // ===================================
        // TRACK COMPLAINT
        // ===================================

        public void TrackAnonymousComplaint()
        {
            string trackingToken =
                ConsoleHelper.GetStringInput(
                "Enter Tracking Token: ");

            AnonymousToken token =
                tokenService.GetByToken(
                    trackingToken);

            if (token == null)
            {
                ConsoleHelper.PrintError(
                    "Invalid Tracking Token");

                return;
            }

            Complaint complaint =
                complaintService.GetById(
                    token.ComplaintID);

            if (complaint == null)
            {
                ConsoleHelper.PrintError(
                    "Complaint Not Found");

                return;
            }

            Console.WriteLine();

            Console.ForegroundColor =
                ConsoleColor.Cyan;

            Console.WriteLine(
                "===== COMPLAINT DETAILS =====");

            Console.ResetColor();

            Console.WriteLine(
                "Complaint ID: " +
                complaint.ComplaintID);

            Console.WriteLine(
                "Title: " +
                complaint.Title);

            Console.WriteLine(
                "Description: " +
                complaint.Description);

            Console.WriteLine(
                "Status: " +
                complaint.Status);

            Console.WriteLine(
                "Priority: " +
                complaint.PriorityLevel);

            Console.WriteLine(
                "Location: " +
                complaint.IncidentLocation);
        }
    }
}
