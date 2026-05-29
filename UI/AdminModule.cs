using CrimeReportingSystem.BLL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.UI
{
    public class AdminModule
    {
        UserService userService =
            ServiceFactory.GetUserService();

        OfficerService officerService =
    ServiceFactory.GetOfficerService();

        // ===================================
        // ADMIN PORTAL
        // ===================================

        public void ShowAdminPortal()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "ADMIN PORTAL");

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

                    AdminLogin();

                    return;

                case 2:

                    RegisterAdmin();

                    return;

                case 3:

                    return;

                default:

                    ConsoleHelper.PrintError(
                        "Invalid Choice");

                    ConsoleHelper.Pause();

                    ShowAdminPortal();

                    break;
            }
        }

        // ===================================
        // REGISTER ADMIN
        // ===================================

        public void RegisterAdmin()
        {
            try
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "ADMIN REGISTER");

                User admin =
                    new User();

                admin.FullName =
                    ConsoleHelper.GetStringInput(
                    "Full Name: ");

                admin.Email =
                    ConsoleHelper.GetStringInput(
                    "Email: ");

                admin.Passwordd =
                    ConsoleHelper.GetStringInput(
                    "Password: ");

                admin.PhoneNumber =
                    ConsoleHelper.GetStringInput(
                    "Phone Number: ");

                admin.Address =
                    ConsoleHelper.GetStringInput(
                    "Address: ");

                admin.RoleID = 1;

                userService.RegisterUser(
                    admin);

                ConsoleHelper.PrintSuccess(
                    "Admin Registered Successfully");

                Console.WriteLine(
                    "\nPlease Login To Continue");

                // DIRECT LOGIN
                AdminLogin();
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(
                    "System Error: " +
                    ex.Message);

                ConsoleHelper.Pause();
            }
        }

        // ===================================
        // ADMIN LOGIN
        // ===================================

        public void AdminLogin()
        {
            while (true)
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "ADMIN LOGIN");

                string email =
                    ConsoleHelper.GetStringInput(
                    "Email: ");

                string password =
                    ConsoleHelper.GetStringInput(
                    "Password: ");

                User admin =
                    userService.Login(
                        email,
                        password);

                // DEBUG CHECK
                if (admin != null)
                {
                    Console.WriteLine(
                        "\nRole ID: " +
                        admin.RoleID);
                }

                if (admin != null &&
                    admin.RoleID == 1)
                {
                    ConsoleHelper.PrintSuccess(
                        "Login Successful");

                    ConsoleHelper.Pause();

                    ShowAdminDashboard(admin);

                    return;
                }
                else
                {
                    ConsoleHelper.PrintError(
                        "Invalid Email or Password");

                    ConsoleHelper.Pause();
                }
            }
        }


        // ===================================
        // REGISTER OFFICER
        // ===================================

        public void RegisterOfficer()
        {
            try
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "REGISTER OFFICER");

                // ===================================
                // USER DETAILS
                // ===================================

                User officer =
                    new User();

                officer.FullName =
                    ConsoleHelper.GetStringInput(
                    "Full Name: ");

                officer.Email =
                    ConsoleHelper.GetStringInput(
                    "Email: ");

                officer.Passwordd =
                    ConsoleHelper.GetStringInput(
                    "Password: ");

                officer.PhoneNumber =
                    ConsoleHelper.GetStringInput(
                    "Phone Number: ");

                officer.Address =
                    ConsoleHelper.GetStringInput(
                    "Address: ");

                officer.RoleID = 2;

                // SAVE USER

                int userID = userService.RegisterUser(
                    officer);

                // ===================================
                // OFFICER DETAILS
                // ===================================

                Officer newOfficer =
                    new Officer();

                newOfficer.UserID =
                    userID;

                newOfficer.BadgeNumber =
                    ConsoleHelper.GetStringInput(
                    "Badge Number: ");

                Console.WriteLine(
                    "\nDEPARTMENTS");

                Console.WriteLine(
                    "1. Investigation");

                Console.WriteLine(
                    "2. Cyber Crime");

                Console.WriteLine(
                    "3. Traffic");

                Console.WriteLine(
                    "4. Narcotics");

                Console.WriteLine(
                    "5. Operations");

                newOfficer.DepartmentID =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Department ID: ");

                newOfficer.RankName =
                    ConsoleHelper.GetStringInput(
                    "Rank Name: ");

                newOfficer.AvailabilityStatus =
                    "Available";

                // SAVE OFFICER

                officerService.AddOfficer(
                    newOfficer);

                // NOTIFICATION


                Notification notification =
                    new Notification();

                notification.UserID =
                    userID;

                notification.Messagee =
                    "Your officer account has been created successfully.";

                notification.CreatedAt =
                    DateTime.Now;

                NotificationService service =
                    ServiceFactory
                    .GetNotificationService();

                service.AddNotification(
                    notification);


                // SUCCESS MESSAGE


                ConsoleHelper.PrintSuccess(
                    "Officer Registered Successfully");

                ConsoleHelper.Pause();

                AuditLog log =
     new AuditLog();

                log.UserID = 1;

                log.ActionType =
                    "REGISTER";

                log.ActionDescription =
                    "New Officer Registered";

                AuditLogService auditService =
                    ServiceFactory
                    .GetAuditLogService();

                auditService.AddLog(log);
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(
                    "Registration Failed: " +
                    ex.Message);

                ConsoleHelper.Pause();
            }

        }

        // ===================================
        // ADMIN DASHBOARD
        // ===================================

        public void ShowAdminDashboard(
            User admin)
        {
            while (true)
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "ADMIN DASHBOARD");

                Console.WriteLine(
                    "1. Register Officer");

                Console.WriteLine(
                    "2. View Officers");

                Console.WriteLine(
                    "3. View Citizens");

                Console.WriteLine(
                    "4. View Complaints");

                Console.WriteLine(
                    "5. Approve Complaint");

                Console.WriteLine(
                    "6. Reject Complaint");

                Console.WriteLine(
                    "7. Assign Officer");

                Console.WriteLine(
                    "8. View Cases");

                Console.WriteLine(
                    "9. Reports");

                Console.WriteLine(
                    "10. Notifications");

                Console.WriteLine(
                    "11. Audit Logs");

                Console.WriteLine(
                    "12. Logout");

                int choice =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Choice: ");

                switch (choice)
                {
                    case 1:

                        RegisterOfficer();

                        break;

                    case 2:

                        ViewOfficers();

                        break;

                    case 3:

                        ViewCitizens();

                        break;

                    case 4:

                        ViewComplaints();

                        break;

                    case 5:

                        ApproveComplaint();

                        break;
                    case 6:

                        RejectComplaint();

                        break;

                    case 7:

                        AssignOfficer();

                        break;
                    case 8:

                        ViewCases();

                        break;

                    case 9:

                        ShowReports();

                        break;

                    case 10:

                        ViewNotifications(
                            admin);

                        break;

                    case 11:

                        ViewAuditLogs();

                        break;

                    case 12:

                        return;

                    default:

                        ConsoleHelper.PrintError(
                            "Invalid Choice");

                        ConsoleHelper.Pause();

                        break;
                }
            }
        }

        // VIEW OFFICER
        public void ViewOfficers()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "ALL OFFICERS");

            List<User> officers =
                userService.GetUsersByRole(2);

            if (officers.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Officers Found");

                ConsoleHelper.Pause();

                return;
            }

            Console.WriteLine(
    "{0,-5} {1,-20} {2,-30} {3,-15}",
    "ID",
    "Name",
    "Email",
    "Phone");

            Console.WriteLine(
                "---------------------------------------------------");

            foreach (User officer in officers)
            {
                Console.WriteLine(
                    "{0,-5} {1,-20} {2,-30} {3,-15}",
                    officer.UserID,
                    officer.FullName,
                    officer.Email,
                    officer.PhoneNumber);
            }

            ConsoleHelper.Pause();
        }


        //VIEW CITIZENS
        public void ViewCitizens()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "ALL CITIZENS");

            List<User> citizens =
                userService.GetUsersByRole(3);

            if (citizens.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Citizens Found");

                ConsoleHelper.Pause();

                return;
            }

            Console.WriteLine(
                "{0,-5} {1,-20} {2,-30} {3,-15}",
                "ID",
                "Name",
                "Email",
                "Phone");

            Console.WriteLine(
                "--------------------------------------------------------------------------");

            foreach (User citizen in citizens)
            {
                Console.WriteLine(
                    "{0,-5} {1,-20} {2,-30} {3,-15}",
                    citizen.UserID,
                    citizen.FullName,
                    citizen.Email,
                    citizen.PhoneNumber);
            }

            ConsoleHelper.Pause();
        }

        //VIEW COMPLAINTS
        public void ViewComplaints()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "ALL COMPLAINTS");

            ComplaintService complaintService =
                ServiceFactory.GetComplaintService();

            List<Complaint> complaints =
                complaintService.GetAll();

            if (complaints.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Complaints Found");

                ConsoleHelper.Pause();

                return;
            }

            Console.WriteLine(
                "{0,-5} {1,-20} {2,-15} {3,-15} {4,-12}",
                "ID",
                "Title",
                "Priority",
                "Status",
                "Anonymous");

            Console.WriteLine(
                "--------------------------------------------------------------------------");

            foreach (Complaint complaint in complaints)
            {
                Console.WriteLine(
                    "{0,-5} {1,-20} {2,-15} {3,-15} {4,-12}",
                    complaint.ComplaintID,
                    complaint.Title,
                    complaint.PriorityLevel,
                    complaint.Status,
                    complaint.IsAnonymous ? "Yes" : "No");
            }

            ConsoleHelper.Pause();
        }

        //APPROVE COMPLAINT
        public void ApproveComplaint()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "PENDING COMPLAINTS");

            ComplaintService complaintService =
                ServiceFactory.GetComplaintService();

            List<Complaint> complaints =
                complaintService.GetAll();

            bool foundPending = false;

            Console.WriteLine(
                "{0,-5} {1,-20} {2,-15}",
                "ID",
                "Title",
                "Status");

            Console.WriteLine(
                "---------------------------------------------");

            foreach (Complaint complaint in complaints)
            {
                if (complaint.Status == "Pending")
                {
                    foundPending = true;

                    Console.WriteLine(
                        "{0,-5} {1,-20} {2,-15}",
                        complaint.ComplaintID,
                        complaint.Title,
                        complaint.Status);
                }
            }

            if (!foundPending)
            {
                ConsoleHelper.PrintError(
                    "No Pending Complaints");

                ConsoleHelper.Pause();

                return;
            }

            int complaintID =
                ConsoleHelper.GetIntInput(
                "\nEnter Complaint ID To Approve: ");

            Complaint complaintData =
                complaintService.GetById(
                    complaintID);

            if (complaintData == null)
            {
                ConsoleHelper.PrintError(
                    "Complaint Not Found");

                ConsoleHelper.Pause();

                return;
            }

            if (complaintData.Status == "Approved")
            {
                ConsoleHelper.PrintError(
                    "Complaint Already Approved");

                ConsoleHelper.Pause();

                return;
            }

            if (complaintData.Status == "Rejected")
            {
                ConsoleHelper.PrintError(
                    "Complaint Already Rejected");

                ConsoleHelper.Pause();

                return;
            }

            bool success =
                complaintService.UpdateStatus(
                    complaintID,
                    "Approved");

            if (success)
            {
                ConsoleHelper.PrintSuccess(
                    "Complaint Approved Successfully");
            }
            else
            {
                ConsoleHelper.PrintError(
                    "Approval Failed");
            }

            AuditLog log =
    new AuditLog();

            log.UserID = 1;

            log.ActionType =
                "APPROVE";

            log.ActionDescription =
                "Complaint Approved";

            AuditLogService service =
                ServiceFactory
                .GetAuditLogService();

            service.AddLog(log);

            ConsoleHelper.Pause();
        }

        //REJECT COMPLAINT
        public void RejectComplaint()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "PENDING COMPLAINTS");

            ComplaintService complaintService =
                ServiceFactory.GetComplaintService();

            List<Complaint> complaints =
                complaintService.GetAll();

            bool foundPending = false;

            Console.WriteLine(
                "{0,-5} {1,-20} {2,-15}",
                "ID",
                "Title",
                "Status");

            Console.WriteLine(
                "---------------------------------------------");

            foreach (Complaint complaint in complaints)
            {
                if (complaint.Status == "Pending")
                {
                    foundPending = true;

                    Console.WriteLine(
                        "{0,-5} {1,-20} {2,-15}",
                        complaint.ComplaintID,
                        complaint.Title,
                        complaint.Status);
                }
            }

            if (!foundPending)
            {
                ConsoleHelper.PrintError(
                    "No Pending Complaints");

                ConsoleHelper.Pause();

                return;
            }

            int complaintID =
                ConsoleHelper.GetIntInput(
                "\nEnter Complaint ID To Reject: ");

            Complaint complaintData =
                complaintService.GetById(
                    complaintID);

            if (complaintData == null)
            {
                ConsoleHelper.PrintError(
                    "Complaint Not Found");

                ConsoleHelper.Pause();

                return;
            }

            if (complaintData.Status == "Rejected")
            {
                ConsoleHelper.PrintError(
                    "Complaint Already Rejected");

                ConsoleHelper.Pause();

                return;
            }

            if (complaintData.Status == "Approved")
            {
                ConsoleHelper.PrintError(
                    "Approved Complaint Cannot Be Rejected");

                ConsoleHelper.Pause();

                return;
            }

            bool success =
                complaintService.UpdateStatus(
                    complaintID,
                    "Rejected");

            if (success)
            {
                ConsoleHelper.PrintSuccess(
                    "Complaint Rejected Successfully");
            }
            else
            {
                ConsoleHelper.PrintError(
                    "Rejection Failed");
            }

            ConsoleHelper.Pause();
        }

        //ASSIGN OFFICER
        public void AssignOfficer()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "ASSIGN OFFICER");

            ComplaintService complaintService =
                ServiceFactory.GetComplaintService();

            UserService userService =
                ServiceFactory.GetUserService();

            CaseService caseService =
                ServiceFactory.GetCaseService();

            List<Complaint> complaints =
                complaintService.GetAll();

            bool found = false;

            Console.WriteLine(
                "\nAPPROVED & UNASSIGNED COMPLAINTS:\n");

            foreach (Complaint complaint in complaints)
            {
                bool assigned =
                    caseService.IsComplaintAssigned(
                        complaint.ComplaintID);

                if (complaint.Status == "Approved"
                    && assigned == false)
                {
                    found = true;

                    Console.WriteLine(
                        "Complaint ID: " +
                        complaint.ComplaintID +
                        " | Title: " +
                        complaint.Title +
                        " | Priority: " +
                        complaint.PriorityLevel);
                }
            }

            if (!found)
            {
                ConsoleHelper.PrintError(
                    "No Unassigned Approved Complaints");

                ConsoleHelper.Pause();

                return;
            }

            Console.WriteLine(
                "\nAVAILABLE OFFICERS:\n");

            List<Officer> officers =
                officerService.GetAll();

            foreach (Officer officer in officers)
            {
                Console.WriteLine(
                    "Officer ID: " +
                    officer.OfficerID +
                    " | Name: " +
                    officer.FullName);
            }

            int complaintID =
                ConsoleHelper.GetIntInput(
                "\nEnter Complaint ID: ");

            int officerID =
                ConsoleHelper.GetIntInput(
                "Enter Officer ID: ");

            Case newCase =
                new Case();

            newCase.ComplaintID =
                complaintID;

            newCase.CurrentOfficerID =
                officerID;

            newCase.CaseStatus = "In Progress";

            newCase.AssignedDate =
                DateTime.Now;

            caseService.CreateCase(
                newCase);

            Notification notification =
    new Notification();

            notification.UserID = officerID;

            notification.Messagee =
                "New case assigned for investigation";

            NotificationService notificationService =
                ServiceFactory
                .GetNotificationService();

            notificationService.AddNotification(
                notification);

            ConsoleHelper.PrintSuccess(
                "Officer Assigned Successfully");

            AuditLog log =
    new AuditLog();

            log.UserID = 1;

            log.ActionType =
                "ASSIGN";

            log.ActionDescription =
                "Officer assigned to case";

            AuditLogService auditService =
                ServiceFactory
                .GetAuditLogService();

            auditService.AddLog(log);

            ConsoleHelper.Pause();
        }


        //VIEW CASES
        public void ViewCases()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "ALL CASES");

            List<Case> cases =
                ServiceFactory
                .GetCaseService()
                .GetAll();

            if (cases.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Cases Found");

                ConsoleHelper.Pause();

                return;
            }

            Console.WriteLine(
"----------------------------------------------------------------------------------------------------------------");

            Console.WriteLine(
            "{0,-8} {1,-12} {2,-10} {3,-20} {4,-15} {5,-15} {6,-15}",
            "CaseID",
            "ComplaintID",
            "OfficerID",
            "Officer Name",
            "Status",
            "Assigned",
            "Completed");

            Console.WriteLine(
            "----------------------------------------------------------------------------------------------------------------");

            foreach (Case c in cases)
            {
                string completedDate =
                    c.ClosedDate == null
                    ? "Not Completed"
                    : Convert.ToDateTime(
                        c.ClosedDate)
                        .ToShortDateString();

                Console.WriteLine(
"{0,-8} {1,-12} {2,-10} {3,-20} {4,-15} {5,-15} {6,-15}",
    c.CaseID,
    c.ComplaintID,
    c.CurrentOfficerID,
    c.OfficerName,
    c.CaseStatus,
    c.AssignedDate
        .ToShortDateString(),
    completedDate);
            }

            ConsoleHelper.Pause();
        }

        //SHOW REPORTS

        public void ShowReports()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "SYSTEM REPORTS");

            ReportService report =
                ServiceFactory
                .GetReportService();

            Console.WriteLine(
                "TOTAL COMPLAINTS: " +
                report.TotalComplaints());

            Console.WriteLine(
                "APPROVED COMPLAINTS: " +
                report.ApprovedComplaints());

            Console.WriteLine(
                "REJECTED COMPLAINTS: " +
                report.RejectedComplaints());

            Console.WriteLine(
                "PENDING COMPLAINTS: " +
                report.PendingComplaints());

            Console.WriteLine();

            Console.WriteLine(
                "TOTAL OFFICERS: " +
                report.TotalOfficers());

            Console.WriteLine(
                "TOTAL CITIZENS: " +
                report.TotalCitizens());

            Console.WriteLine();

            Console.WriteLine(
                "TOTAL CASES: " +
                report.TotalCases());

            Console.WriteLine(
                "CLOSED CASES: " +
                report.ClosedCases());

            Console.WriteLine(
                "IN PROGRESS CASES: " +
                report.InProgressCases());

            ConsoleHelper.Pause();
        }

        public void ViewNotifications(
    User admin)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "NOTIFICATIONS");

            NotificationService service =
                ServiceFactory
                .GetNotificationService();

            List<Notification> notifications =
                service.GetUserNotifications(
                    admin.UserID);

            if (notifications.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Notifications Found");

                ConsoleHelper.Pause();

                return;
            }

            foreach (Notification n
                in notifications)
            {
                Console.WriteLine(
                    "--------------------------------");

                Console.WriteLine(
                    "Notification ID: " +
                    n.NotificationID);

                Console.WriteLine(
                    "Message: " +
                    n.Messagee);

                Console.WriteLine(
                    "Date: " +
                    n.CreatedAt);
            }

            ConsoleHelper.Pause();
        }

        //VIEW AUDIT LOGS

        public void ViewAuditLogs()
        {
            try
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "AUDIT LOGS");

                AuditLogService service =
                    ServiceFactory
                    .GetAuditLogService();

                List<AuditLog> logs =
                    service.GetAllLogs();

                if (logs.Count == 0)
                {
                    ConsoleHelper.PrintError(
                        "No Audit Logs Found");

                    ConsoleHelper.Pause();

                    return;
                }

                Console.WriteLine(
    "{0,-7} {1,-8} {2,-25} {3,-40} {4,-15}",
    "LogID",
    "UserID",
    "ActionType",
    "Description",
    "Date");

                Console.WriteLine(
    new string('-', 95));

                foreach (AuditLog log in logs)
                {
                    Console.WriteLine(
    "{0,-7} {1,-8} {2,-25} {3,-40} {4,-15}",
                        log.LogID,
                        log.UserID,
                        log.ActionType,
                        log.ActionDescription,
                        log.ActionDate
                        .ToShortDateString());
                }

                ConsoleHelper.Pause();
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(
                    "System Error: " +
                    ex.Message);

                ConsoleHelper.Pause();
            }
        }
    }
}
