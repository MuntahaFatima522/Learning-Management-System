using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;

namespace DbFinal.DL
{
    internal class Notification_CRUD
    {
        public static void AddNotification(Notification note)
        {
            string insertQuery = $"INSERT INTO notifications (SenderID, ReceiverID, Message) " +
                                 $"VALUES ({note.SenderID}, {note.ReceiverID}, '{note.Message}')";
            DatabaseHelper.Instance.Update(insertQuery);
        }
        public static DataTable GetAllNotificationsByID(int receiverID)
        {
            string query = $"call stp_GetUnreadNotificationsByReceiverID({receiverID})";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetAllNotificationsByStatusID(int userID)
        {
            string query = $"SELECT * FROM notifications where StatusID = 15 AND ReceiverID ={LoggedInUser.userID} ";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
      
        public static void UpdateNotificationtoRead(int notificationId)
        {
            string updateQuery = $"UPDATE notifications SET StatusID = 14 " +
                               $"WHERE NotificationID = {notificationId}";
            DatabaseHelper.Instance.Update(updateQuery);
        }
       
    }
}
