using CrimeReportingSystem.DAL;
using CrimeReportingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public class NotificationService
    {
        NotificationRepository repo =
            new NotificationRepository();

        // ===================================
        // ADD NOTIFICATION
        // ===================================

        public void AddNotification(
            Notification notification)
        {
            repo.AddNotification(
                notification);
        }

        // ===================================
        // GET USER NOTIFICATIONS
        // ===================================

        public List<Notification>
        GetUserNotifications(
            int userID)
        {
            return repo.GetUserNotifications(
                userID);
        }
    }
}
