using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Notification
    {
        public int NotificationID { get; private set; }
        public int SenderID { get; private set; }
        public int ReceiverID { get; private set; }
        public string Message { get; private set; }
        public DateTime Timestamp { get; private set; }
        public int StatusID { get; private set; }

        public Notification(int senderID, int receiverID, string message)
        {
            SenderID = senderID;
            ReceiverID = receiverID;
            Message = message;
           }
    }
}
