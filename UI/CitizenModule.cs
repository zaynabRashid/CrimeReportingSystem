using CrimeReportingSystem.BLL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.UI
{
    public class CitizenModule
    {
        UserService userService =
            ServiceFactory.GetUserService();

        ComplaintService complaintService =
            ServiceFactory.GetComplaintService();

        // ===================================
        // CITIZEN PORTAL
        // ===================================

        public void ShowCitizenPortal()
        {
            while (true)
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "CITIZEN PORTAL");

                Console.WriteLine(
                    "1. Login");

                Console.WriteLine(
                    "2. Register");

                Console.WriteLine(
                    "3. Back");

                int choice =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Choice: ");

                switch (choice)
                {
                    case 1:

                        CitizenLogin();

                        break;

                    case 2:

                        RegisterCitizen();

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
        // REGISTER CITIZEN
        // ===================================

        public void RegisterCitizen()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "REGISTER CITIZEN");

            User citizen =
                new User();

            citizen.FullName =
                ConsoleHelper.GetStringInput(
                "Full Name: ");

            citizen.Email =
                ConsoleHelper.GetStringInput(
                "Email: ");

            citizen.Passwordd =
                ConsoleHelper.GetStringInput(
                "Password: ");

            citizen.PhoneNumber =
    ConsoleHelper.GetStringInput(
    "Phone Number: ");

citizen.Address =
    ConsoleHelper.GetStringInput(
    "Address: ");

            citizen.RoleID = 3;

            userService.RegisterUser(
                citizen);

            ConsoleHelper.PrintSuccess(
                "Citizen Registered Successfully");

            ConsoleHelper.Pause();
        }

        // ===================================
        // CITIZEN LOGIN
        // ===================================

        public void CitizenLogin()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "CITIZEN LOGIN");

            string email =
                ConsoleHelper.GetStringInput(
                "Email: ");

            string password =
                ConsoleHelper.GetStringInput(
                "Password: ");

            User citizen =
                userService.Login(
                    email,
                    password);

            if (citizen != null &&
                citizen.RoleID == 3)
            {
                ShowCitizenDashboard(
                    citizen);
            }
            else
            {
                ConsoleHelper.PrintError(
                    "Invalid Credentials");

                ConsoleHelper.Pause();
            }
        }

        // ===================================
        // CITIZEN DASHBOARD
        // ===================================

        public void ShowCitizenDashboard(
            User citizen)
        {
            while (true)
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "CITIZEN DASHBOARD");

                Console.WriteLine(
                    "1. File Complaint");

                Console.WriteLine(
                    "2. Track Complaint");

                Console.WriteLine(
                    "3. View Complaint History");

                Console.WriteLine(
                    "4. Notifications");

                Console.WriteLine(
                    "5. View Profile");

                Console.WriteLine(
                    "6. Logout");

                int choice =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Choice: ");

                switch (choice)
                {
                    case 1:

                        FileComplaint(
                            citizen,
                            false);

                        break;

                    case 2:

                        TrackComplaint(
                            citizen);

                        break;

                    case 3:

                        ViewComplaintHistory( citizen);

                        break;


                    case 4:
                        
                        ViewNotifications(
                            citizen);
                        break;

                    case 5:

                        ViewProfile(
                            citizen);

                        break;

                    case 6:

                        return;

                    default:

                        ConsoleHelper.PrintError(
                            "Invalid Choice");

                        break;
                }

                ConsoleHelper.Pause();
            }
        }
        // ===================================
        // FILE COMPLAINT
        // ===================================

        public void FileComplaint(
            User citizen,
            bool isAnonymous)
        {
            ConsoleHelper.Clear();

            if (isAnonymous)
            {
                ConsoleHelper.PrintTitle(
                    "FILE ANONYMOUS COMPLAINT");
            }
            else
            {
                ConsoleHelper.PrintTitle(
                    "FILE COMPLAINT");
            }

            Complaint complaint =
                new Complaint();

            // NORMAL USER
            if (!isAnonymous)
            {
                complaint.CitizenID =
                    citizen.UserID;
            }


            // COMPLAINT TYPE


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

            int typeChoice = ConsoleHelper.GetIntInput( "\nEnter Choice: ");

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

                    break;
            }

            // DESCRIPTION
            complaint.Description =
                ConsoleHelper.GetStringInput(
                "\nEnter Complaint Description: ");

            // LOCATION
            complaint.IncidentLocation =
                ConsoleHelper.GetStringInput(
                "Enter Incident Location: ");

            // INCIDENT DATE
            complaint.IncidentDate =
                DateTime.Now;

            // PRIORITY


            Console.WriteLine(
                "\nSELECT PRIORITY");

            Console.WriteLine("1. Low");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. High");

            int priorityChoice =
                ConsoleHelper.GetIntInput(
                "\nEnter Choice: ");

            switch (priorityChoice)
            {
                case 1:

                    complaint.PriorityLevel =
                        "Low";

                    break;

                case 2:

                    complaint.PriorityLevel =
                        "Medium";

                    break;

                case 3:

                    complaint.PriorityLevel =
                        "High";

                    break;

                default:

                    complaint.PriorityLevel =
                        "Medium";

                    break;
            }

            complaint.Status =
                "Pending";

            complaint.IsEmergency =
                false;

            complaint.IsAnonymous =
                isAnonymous;

            complaint.CreatedAt =
                DateTime.Now;

            // SAVE COMPLAINT
            Console.WriteLine(
    "Logged In User ID: " +
    citizen.UserID);


            int complaintId =
                complaintService
                .FileComplaint(
                    complaint);

            Notification notification =
    new Notification();

            notification.UserID = 1;

            notification.Messagee =
                "New complaint submitted";

            NotificationService notificationService =
                ServiceFactory
                .GetNotificationService();

            notificationService.AddNotification(
                notification);
            // AUDIT LOG

            AuditLog log =
                new AuditLog();

            if (!isAnonymous)
            {
                log.UserID =
                    citizen.UserID;
            }

            log.ActionType =
                "FILE COMPLAINT";

            log.ActionDescription =
                "Complaint Filed ID: "
                + complaintId;

            AuditLogService logService =
                ServiceFactory
                .GetAuditLogService();

            logService.AddLog(log);

            ConsoleHelper.PrintSuccess(
                "Complaint Filed Successfully");
        }

        // ===================================
        // TRACK COMPLAINT
        // ===================================
        public void TrackComplaint(
    User citizen)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "TRACK COMPLAINT");

            List<Complaint> complaints =
                complaintService
                .GetComplaintsByCitizen(
                    citizen.UserID);

            if (complaints.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Active Complaints Found");

                return;
            }

            foreach (Complaint complaint
                in complaints)
            {
                Console.WriteLine(
                    "\n====================================");

                Console.WriteLine(
                    "Complaint ID   : "
                    + complaint.ComplaintID);

                Console.WriteLine(
                    "Complaint Type : "
                    + complaint.Title);

                Console.WriteLine(
                    "Status         : "
                    + complaint.Status);

                Console.WriteLine(
                    "Priority       : "
                    + complaint.PriorityLevel);

                Console.WriteLine(
                    "Location       : "
                    + complaint.IncidentLocation);

                Console.WriteLine(
                    "Anonymous      : "
                    + complaint.IsAnonymous);

                Console.WriteLine(
                    "====================================");
            }
        }

        // ===================================
        // VIEW COMPLAINT HISTORY
        // ===================================
        public void ViewComplaintHistory(
    User citizen)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "COMPLAINT HISTORY");

            List<Complaint> complaints =
               complaintService
.GetAllComplaintsByCitizen(
    citizen.UserID);

            if (complaints.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Complaint History Found");

                return;
            }

            Console.WriteLine(
        "{0,-10} {1,-25} {2,-15} {3,-15}",
        "ID",
        "TYPE",
        "STATUS",
        "PRIORITY");

            Console.WriteLine(
                new string('-', 70));

            foreach (Complaint complaint
                in complaints)
            {
                Console.WriteLine(
        "{0,-10} {1,-25} {2,-15} {3,-15}",
                    complaint.ComplaintID,
                    complaint.Title,
                    complaint.Status,
                    complaint.PriorityLevel);
            }
        }

        // ===================================
        // VIEW NOTIFICATIONS
        // ===================================
        public void ViewNotifications(
    User citizen)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "NOTIFICATIONS");

            NotificationService service =
                ServiceFactory
                .GetNotificationService();

            List<Notification> notifications =
                service.GetUserNotifications(
                    citizen.UserID);

            if (notifications.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Notifications Found");

                return;
            }

            foreach (Notification n
                in notifications)
            {
                Console.WriteLine(
        "\n====================================");

                Console.WriteLine(
                    "Message : "
                    + n.Messagee);

                Console.WriteLine(
                    "Date    : "
                    + n.SentAt
                    .ToShortDateString());

                Console.WriteLine(
        "====================================");
            }
        }

        // ===================================
        // VIEW PROFILE
        // ===================================
        public void ViewProfile(
    User citizen)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "MY PROFILE");

            Console.WriteLine(
                "User ID      : "
                + citizen.UserID);

            Console.WriteLine(
                "Full Name    : "
                + citizen.FullName);

            Console.WriteLine(
                "Email        : "
                + citizen.Email);

            Console.WriteLine(
                "Phone Number : "
                + citizen.PhoneNumber);

            Console.WriteLine(
                "Address      : "
                + citizen.Address);

            Console.WriteLine(
                "Role         : Citizen");
        }
    }
}
