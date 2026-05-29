using CrimeReportingSystem.BLL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.UI
{
    public class OfficerModule
    {
        UserService userService =
            ServiceFactory.GetUserService();

        // ===================================
        // OFFICER PORTAL
        // ===================================

        public void ShowOfficerPortal()
        {
            while (true)
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "OFFICER PORTAL");

                Console.WriteLine(
                    "1. Login");

                Console.WriteLine(
                    "2. Back");

                int choice =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Choice: ");

                switch (choice)
                {
                    case 1:

                        OfficerLogin();

                        break;

                    case 2:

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
        // OFFICER LOGIN
        // ===================================

        public void OfficerLogin()
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "OFFICER LOGIN");

            string email =
                ConsoleHelper.GetStringInput(
                "Email: ");

            string password =
                ConsoleHelper.GetStringInput(
                "Password: ");

            User officer =
                userService.Login(
                    email,
                    password);

            if (officer != null &&
                officer.RoleID == 2)
            {
                ShowOfficerDashboard(
                    officer);
            }
            else
            {
                ConsoleHelper.PrintError(
                    "Invalid Credentials");

                ConsoleHelper.Pause();
            }
        }

        // ===================================
        // OFFICER DASHBOARD
        // ===================================

        public void ShowOfficerDashboard(
            User officer)
        {
            while (true)
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "OFFICER DASHBOARD");

                Console.WriteLine(
                    "1. View Assigned Cases");

                Console.WriteLine(
                    "2. Case Update");

                Console.WriteLine(
                    "3. Upload Evidence");

                Console.WriteLine(
                    "4. Close Case");

                Console.WriteLine(
                    "5. View Notifications");

                Console.WriteLine(
                    "6. View Performance");

                Console.WriteLine(
                    "7. Logout");

                int choice =
                    ConsoleHelper.GetIntInput(
                    "\nEnter Choice: ");

                switch (choice)
                {
                    case 1:

                        ViewAssignedCases(
                            officer);

                        break;

                    case 2:

                        UpdateCaseStatus(
                            officer);

                        break;

                    case 3:

                        UploadEvidence(
                            officer);

                        break;

                    case 4:

                        CloseCase(officer);

                        break;

                    case 5:

                        ViewNotifications(
                            officer);

                        break;

                    case 6:

                        ViewPerformance(
                            officer);

                        break;

                    case 7:

                        return;

                    default:

                        ConsoleHelper.PrintError(
                            "Invalid Choice");

                        break;
                }

                ConsoleHelper.Pause();
            }

        }

        CaseService caseService =
    ServiceFactory
    .GetCaseService();

        //VIEW ASSIGNED CASE
        public void ViewAssignedCases(
    User officer)
        {
            try
            {
                ConsoleHelper.Clear();

                ConsoleHelper.PrintTitle(
                    "ASSIGNED CASES");

                OfficerService officerService =
    ServiceFactory.GetOfficerService();

                Officer officerData =
                    officerService.GetOfficerByUserID(
                        officer.UserID);

                List<Case> cases =
                    caseService.GetOfficerCases(
                        officerData.OfficerID);

                if (cases.Count == 0)
                {
                    ConsoleHelper.PrintError(
                        "No Cases Assigned");

                    return;
                }

                Console.WriteLine(
"{0,-10} {1,-15} {2,-30} {3,-20} {4,-15}",
"CaseID",
"ComplaintID",
"Complaint Title",
"Status",
"Assigned");

                Console.WriteLine(
                    new string('-', 60));

                foreach (Case c in cases)
                {
                    Console.WriteLine(
"{0,-10} {1,-15} {2,-30} {3,-20} {4,-15}",
c.CaseID,
c.ComplaintID,
c.ComplaintTitle,
c.CaseStatus,
c.AssignedDate.ToShortDateString());
                }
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
        // UPDATE CASE STATUS
        // ===================================

        public void UpdateCaseStatus(
            User officer)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "ASSIGNED CASES");

            // GET ASSIGNED CASES
            OfficerService officerService =
    ServiceFactory.GetOfficerService();

            Officer officerData =
                officerService.GetOfficerByUserID(
                    officer.UserID);

            Console.WriteLine(
    "Officer UserID: " + officer.UserID);

            Console.WriteLine(
                "OfficerID Found: " +
                officerData.OfficerID);

            Console.ReadKey();

            List<Case> assignedCases =
                caseService.GetCasesByOfficer(
                    officerData.OfficerID);

            // CHECK IF NO CASES
            if (assignedCases.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Cases Assigned");


                return;
            }

            // SHOW ONLY NON-CLOSED CASES
            List<Case> activeCases =
                assignedCases
                .Where(c => c.CaseStatus != "Closed")
                .ToList();

            // CHECK IF ALL CASES CLOSED
            if (activeCases.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "All Assigned Cases Are Closed");

                return;
            }

            // DISPLAY ACTIVE CASES
            foreach (Case c in activeCases)
            {
                Console.WriteLine(
                    "Case ID: " + c.CaseID +
                    " | Complaint ID: " + c.ComplaintID +
                    " | Status: " + c.CaseStatus);
            }

            int caseId =
                ConsoleHelper.GetIntInput(
                "\nEnter Case ID: ");

            // CHECK VALID CASE
            Case selectedCase =
                activeCases
                .FirstOrDefault(
                    c => c.CaseID == caseId);

            if (selectedCase == null)
            {
                ConsoleHelper.PrintError(
                    "Invalid Case ID");

                return;
            }

            Console.WriteLine(
                "\n1. Open");

            Console.WriteLine(
                "2. In Progress");

            Console.WriteLine(
                "3. Closed");

            int statusChoice =
                ConsoleHelper.GetIntInput(
                "\nSelect Status: ");

            string status = "";

            switch (statusChoice)
            {
                case 1:

                    status = "Open";

                    break;

                case 2:

                    status = "In Progress";

                    break;

                case 3:

                    status = "Closed";

                    break;

                default:

                    ConsoleHelper.PrintError(
                        "Invalid Status");

                    return;
            }

            // UPDATE STATUS

            string remarks = "";

            if (status == "Closed")
            {
                remarks =
                    ConsoleHelper.GetStringInput(
                    "\nEnter Closing Remarks: ");
            }
            caseService.UpdateCaseStatus(
                caseId,
                status,
                remarks);

            // SUCCESS MESSAGE
            ConsoleHelper.PrintSuccess(
                "Case Status Updated Successfully");


        Notification notification =
    new Notification();

            notification.UserID = 1;

            notification.Messagee =
                "Officer updated a case status";

            NotificationService notificationService =
                ServiceFactory
                .GetNotificationService();

            notificationService.AddNotification(
                notification);

            // SAVE AUDIT LOG
            AuditLog log =
                new AuditLog();

            log.UserID =
                officer.UserID;

            log.ActionType =
                "CASE UPDATE";

            log.ActionDescription =
                "Case Status Changed To " +
                status;

            AuditLogService logService =
                ServiceFactory
                .GetAuditLogService();

            logService.AddLog(log);

            ConsoleHelper.PrintSuccess(
                "Case Status Updated Successfully");

            ConsoleHelper.Pause();
        }

        //UPLOAD EVIDENCE

        public void UploadEvidence(
    User officer)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "UPLOAD EVIDENCE");

            ViewAssignedCases(officer);

            int caseId =
                ConsoleHelper.GetIntInput(
                "\nEnter Case ID: ");

            EvidenceService evidenceService =
    ServiceFactory
    .GetEvidenceService();

            List<Evidence> previousEvidence =
                evidenceService
                .GetEvidenceByCase(
                    caseId);

            Console.WriteLine(
                "\nPREVIOUS EVIDENCE:\n");

            if (previousEvidence.Count == 0)
            {
                Console.WriteLine(
                    "No Previous Evidence");
            }
            else
            {
                foreach (Evidence e
                    in previousEvidence)
                {
                    Console.WriteLine(
                        "• " + e.FileNamee);
                }
            }

            // CHECK STATUS
            string status =
                caseService.GetCaseStatus(
                    caseId);

            if (status == "Closed")
            {
                ConsoleHelper.PrintError(
                    "Cannot Upload Evidence To Closed Case");

                return;
            }

            string fileName =
                ConsoleHelper.GetStringInput(
                "\nEnter File Name: ");

            bool exists =
    evidenceService
    .EvidenceExists(
        caseId,
        fileName);

if (exists)
{
    ConsoleHelper.PrintError(
        "Evidence File Already Exists");


    return;
}

            string filePath =
                ConsoleHelper.GetStringInput(
                "\nEnter File Path: ");

            string fileHash =
                ConsoleHelper.GetStringInput(
                "\nEnter File Hash: ");

            Evidence evidence =
                new Evidence();

            evidence.CaseID =
                caseId;

            evidence.FileNamee =
                fileName;

            evidence.FilePath =
                filePath;

            evidence.FileHash =
                fileHash;

            evidence.UploadedBy =
                officer.UserID;

            EvidenceService service =
                ServiceFactory
                .GetEvidenceService();

            service.AddEvidence(
                evidence);

            Notification notification =
    new Notification();

            notification.UserID = 1;

            notification.Messagee =
                "Officer uploaded the evidence";

            NotificationService notificationService =
                ServiceFactory
                .GetNotificationService();

            notificationService.AddNotification(
                notification);

            // AUDIT LOG
            AuditLog log =
                new AuditLog();

            log.UserID =
                officer.UserID;

            log.ActionType =
                "UPLOAD EVIDENCE";

            log.ActionDescription =
                "Evidence uploaded for Case ID "
                + caseId;

            AuditLogService logService =
                ServiceFactory
                .GetAuditLogService();

            logService.AddLog(log);

            ConsoleHelper.PrintSuccess(
                "Evidence Uploaded Successfully");

            ConsoleHelper.Pause();
        }


        // CLOSE CASE

        public void CloseCase(
            User officer)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "CLOSE CASE");

            // SHOW ACTIVE CASES
            ViewAssignedCases(
                officer);

            int caseId =
                ConsoleHelper.GetIntInput(
                "\nEnter Case ID To Close: ");

            // CHECK CURRENT STATUS
            string status =
                caseService.GetCaseStatus(
                    caseId);

            if (status == "Closed")
            {
                ConsoleHelper.PrintError(
                    "Case Already Closed");

                return;
            }

            string remarks =
                ConsoleHelper.GetStringInput(
                "\nEnter Closing Remarks: ");


            caseService.CloseCase(
                caseId,
                remarks);

            Notification notification =
    new Notification();

            notification.UserID = 1;

            notification.Messagee =
                "Officer closed a case";

            NotificationService notificationService =
                ServiceFactory
                .GetNotificationService();

            notificationService.AddNotification(
                notification);

            // AUDIT LOG
            AuditLog log =
                new AuditLog();

            log.UserID =
                officer.UserID;

            log.ActionType =
                "CLOSE CASE";

            log.ActionDescription =
                "Closed Case ID " +
                caseId;

            AuditLogService logService =
                ServiceFactory
                .GetAuditLogService();

            logService.AddLog(log);

            ConsoleHelper.PrintSuccess(
                "Case Closed Successfully");

            ConsoleHelper.Pause();
        }

        // VIEW NOTIFICATIONS

        public void ViewNotifications(
            User officer)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "NOTIFICATIONS");

            NotificationService service =
                ServiceFactory
                .GetNotificationService();

            List<Notification> notifications =
                service.GetUserNotifications(
                    officer.UserID);

            if (notifications.Count == 0)
            {
                ConsoleHelper.PrintError(
                    "No Notifications Found");

                return;
            }

            Console.WriteLine(
        "{0,-10} {1,-45} {2,-20}",
        "ID",
        "MESSAGE",
        "DATE");

            Console.WriteLine(
                new string('-', 80));

            foreach (Notification n
                in notifications)
            {
                Console.WriteLine(
        "{0,-10} {1,-45} {2,-20}",
                    n.NotificationID,
                    n.Messagee,
                    n.SentAt
                    .ToShortDateString());
            }

            ConsoleHelper.Pause();
        }

        // VIEW PERFORMANCE

        public void ViewPerformance(
            User officer)
        {
            ConsoleHelper.Clear();

            ConsoleHelper.PrintTitle(
                "OFFICER PERFORMANCE");

            OfficerService officerService =
                ServiceFactory
                .GetOfficerService();

            Officer officerData =
                officerService
                .GetOfficerByUserID(
                    officer.UserID);

            PerformanceService service =
                ServiceFactory
                .GetPerformanceService();

            OfficerPerformance performance =
                service.GetPerformanceByOfficer(
                    officerData.OfficerID);

            int resolvedCases =
    caseService
    .GetResolvedCasesCount(
        officerData.OfficerID);

            if (performance == null)
            {
                ConsoleHelper.PrintError(
                    "No Performance Data Found");

                ConsoleHelper.Pause();

                return;
            }
            Console.WriteLine(
                "\nCases Resolved        : "
                + resolvedCases);

            if (resolvedCases == 0)
            {
                Console.WriteLine(
                    "Average Response Time : N/A");

                Console.WriteLine(
                    "Officer Rating        : N/A");
            }
            else
            {
                Console.WriteLine(
                    "Average Response Time : "
                    + performance.AverageResponseTime
                    + " Hours");

                Console.WriteLine(
                    "Officer Rating        : "
                    + performance.Rating
                    + " / 5");
            }

            ConsoleHelper.Pause();
        }
    }
}
